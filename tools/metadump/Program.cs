using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Collections.Immutable;
using System.Reflection.Metadata.Ecma335;
// Usage: dump <dll> <typeRegex>   -> prints matching types with fields, props, methods (signatures)
var path = args[0]; var rx = new System.Text.RegularExpressions.Regex(args[1]);
using var fs = File.OpenRead(path); using var pe = new PEReader(fs); var md = pe.GetMetadataReader();
var prov = new Sig(md);
foreach (var th in md.TypeDefinitions) {
  var t = md.GetTypeDefinition(th);
  var name = FullName(md, t);
  if (!rx.IsMatch(name)) continue;
  var bt = t.BaseType.IsNil ? "" : " : " + TypeName(md, t.BaseType);
  if (!(args.Length > 2 && args[2].StartsWith("find:"))) Console.WriteLine($"\n== {(t.Attributes.HasFlag(TypeAttributes.Interface)?"interface ":"")}{name}{bt}");
  if (args.Length > 2 && args[2]=="names") continue;
  if (args.Length > 2 && args[2].StartsWith("find:")) { var frx = new System.Text.RegularExpressions.Regex(args[2].Substring(5));
    foreach (var mh in t.GetMethods()) { var m = md.GetMethodDefinition(mh); if (m.RelativeVirtualAddress==0) continue; var il = pe.GetMethodBody(m.RelativeVirtualAddress).GetILReader();
      while (il.RemainingBytes>0) { int op = il.ReadByte(); if (op==0xFE) op = 0xFE00 | il.ReadByte(); var info = Ops.Get(op); if (info==null) break; string arg="";
        switch(info.Value.size){ case 1: il.ReadSByte(); break; case 2: il.ReadInt16(); break; case 4: { int v = il.ReadInt32(); if (info.Value.tok) arg = Tok(md, v, prov); break; } case 8: il.ReadInt64(); break; case -1: { int n = il.ReadInt32(); for(int k=0;k<n;k++) il.ReadInt32(); break; } }
        if (arg.Length>0 && frx.IsMatch(arg)) Console.WriteLine($"  {md.GetString(m.Name)} -> {info.Value.name} {arg}"); } } continue; }
  if (args.Length > 2 && args[2].StartsWith("il:")) { var mrx = new System.Text.RegularExpressions.Regex(args[2].Substring(3));
    foreach (var mh in t.GetMethods()) { var m = md.GetMethodDefinition(mh); var mn = md.GetString(m.Name); if (!mrx.IsMatch(mn) || m.RelativeVirtualAddress==0) continue;
      Console.WriteLine($"  -- {mn}{m.DecodeSignature(prov,null).ParameterTypes.Length}"); var body = pe.GetMethodBody(m.RelativeVirtualAddress); var il = body.GetILReader();
      while (il.RemainingBytes>0) { int op = il.ReadByte(); if (op==0xFE) op = 0xFE00 | il.ReadByte();
        var info = Ops.Get(op); if (info==null){ Console.WriteLine($"    ?op {op:X}"); break; }
        string arg="";
        switch(info.Value.size){ case 0: break; case 1: arg = il.ReadSByte().ToString(); break; case 2: arg = il.ReadInt16().ToString(); break;
          case 4: { int v = il.ReadInt32(); if (info.Value.tok) arg = Tok(md, v, prov); else arg = v.ToString(); break; }
          case 8: il.ReadInt64(); break; case -1: { int n = il.ReadInt32(); for(int k=0;k<n;k++) il.ReadInt32(); break; } }
        if (info.Value.show || Environment.GetEnvironmentVariable("ALLOPS")=="1") Console.WriteLine($"    {info.Value.name} {arg}"); } } continue; }
  foreach (var fh in t.GetFields()) { var f = md.GetFieldDefinition(fh); var st = f.Attributes.HasFlag(FieldAttributes.Static)?"static ":""; var acc = (f.Attributes & FieldAttributes.FieldAccessMask)==FieldAttributes.Public?"public ":"";
    Console.WriteLine($"  F {acc}{st}{f.DecodeSignature(prov, null)} {md.GetString(f.Name)}"); }
  foreach (var ph in t.GetProperties()) { var p = md.GetPropertyDefinition(ph); var s = p.DecodeSignature(prov, null); Console.WriteLine($"  P {s.ReturnType} {md.GetString(p.Name)}"); }
  foreach (var mh in t.GetMethods()) { var m = md.GetMethodDefinition(mh); var s = m.DecodeSignature(prov, null);
    var ps = new List<string>(); int i=0; var pn = m.GetParameters().Select(h=>md.GetParameter(h)).Where(p=>p.SequenceNumber>0).OrderBy(p=>p.SequenceNumber).Select(p=>md.GetString(p.Name)).ToList();
    foreach (var pt in s.ParameterTypes) { ps.Add(pt + " " + (i<pn.Count?pn[i]:"")); i++; }
    var acc = (m.Attributes & MethodAttributes.MemberAccessMask)==MethodAttributes.Public?"public ":"";
    var st = m.Attributes.HasFlag(MethodAttributes.Static)?"static ":""; var vi = m.Attributes.HasFlag(MethodAttributes.Virtual)?"virtual ":"";
    Console.WriteLine($"  M {acc}{st}{vi}{s.ReturnType} {md.GetString(m.Name)}({string.Join(", ", ps)})"); }
}
static string Tok(MetadataReader md, int v, Sig prov){ if (((uint)v>>24)==0x70) return "\""+md.GetUserString(MetadataTokens.UserStringHandle(v & 0xFFFFFF))+"\"";
  try { var h = MetadataTokens.EntityHandle(v); switch(h.Kind){
    case HandleKind.MethodDefinition: { var m = md.GetMethodDefinition((MethodDefinitionHandle)h); return FullName(md, md.GetTypeDefinition(m.GetDeclaringType()))+"::"+md.GetString(m.Name); }
    case HandleKind.MemberReference: { var r = md.GetMemberReference((MemberReferenceHandle)h); string par = r.Parent.Kind==HandleKind.TypeSpecification ? "spec" : TypeName(md, r.Parent); return par+"::"+md.GetString(r.Name); }
    case HandleKind.MethodSpecification: { var ms = md.GetMethodSpecification((MethodSpecificationHandle)h); return "<generic> "+Tok(md, MetadataTokens.GetToken(ms.Method), prov); }
    case HandleKind.FieldDefinition: { var f = md.GetFieldDefinition((FieldDefinitionHandle)h); return FullName(md, md.GetTypeDefinition(f.GetDeclaringType()))+"::"+md.GetString(f.Name); }
    case HandleKind.TypeDefinition: case HandleKind.TypeReference: return TypeName(md, h);
    case HandleKind.UserString: return "\""+md.GetUserString(MetadataTokens.UserStringHandle(v & 0xFFFFFF))+"\"";
    default: return h.Kind.ToString(); } } catch { if ((v>>24)==0x70) return "\""+md.GetUserString(MetadataTokens.UserStringHandle(v & 0xFFFFFF))+"\""; return "tok"; } }
static string FullName(MetadataReader md, TypeDefinition t){ var n = md.GetString(t.Name); if (t.IsNested) return FullName(md, md.GetTypeDefinition(t.GetDeclaringType()))+"+"+n; var ns = md.GetString(t.Namespace); return ns.Length>0? ns+"."+n : n; }
static string TypeName(MetadataReader md, EntityHandle h){ switch(h.Kind){ case HandleKind.TypeDefinition: return FullName(md, md.GetTypeDefinition((TypeDefinitionHandle)h)); case HandleKind.TypeReference: { var r = md.GetTypeReference((TypeReferenceHandle)h); var ns=md.GetString(r.Namespace); return (ns.Length>0?ns+".":"")+md.GetString(r.Name);} default: return h.Kind.ToString(); } }
class Sig : ISignatureTypeProvider<string, object> {
  MetadataReader md; public Sig(MetadataReader m){md=m;}
  public string GetArrayType(string e, ArrayShape s)=>e+"[,]"; public string GetByReferenceType(string e)=>"ref "+e;
  public string GetFunctionPointerType(MethodSignature<string> s)=>"fnptr"; public string GetGenericInstantiation(string g, ImmutableArray<string> a)=>g.Split('`')[0]+"<"+string.Join(",",a)+">";
  public string GetGenericMethodParameter(object c,int i)=>"!!"+i; public string GetGenericTypeParameter(object c,int i)=>"!"+i;
  public string GetModifiedType(string m,string u,bool r)=>u; public string GetPinnedType(string e)=>e; public string GetPointerType(string e)=>e+"*";
  public string GetPrimitiveType(PrimitiveTypeCode c)=>c.ToString().ToLower(); public string GetSZArrayType(string e)=>e+"[]";
  public string GetTypeFromDefinition(MetadataReader r, TypeDefinitionHandle h, byte k){ var t=r.GetTypeDefinition(h); var n=r.GetString(t.Name); var ns=r.GetString(t.Namespace); return ns.Length>0?ns+"."+n:n; }
  public string GetTypeFromReference(MetadataReader r, TypeReferenceHandle h, byte k){ var t=r.GetTypeReference(h); var n=r.GetString(t.Name); var ns=r.GetString(t.Namespace); return ns.Length>0?ns+"."+n:n; }
  public string GetTypeFromSpecification(MetadataReader r, object c, TypeSpecificationHandle h, byte k)=>"spec";
}

static class Ops {
  static Dictionary<int,(string name,int size,bool tok,bool show)> d = Build();
  public static (string name,int size,bool tok,bool show)? Get(int op) => d.TryGetValue(op, out var v) ? v : null;
  static Dictionary<int,(string,int,bool,bool)> Build(){ var r = new Dictionary<int,(string,int,bool,bool)>();
    foreach (var f in typeof(System.Reflection.Emit.OpCodes).GetFields()) { var oc = (System.Reflection.Emit.OpCode)f.GetValue(null); int sz = oc.OperandType switch {
      System.Reflection.Emit.OperandType.InlineNone=>0, System.Reflection.Emit.OperandType.ShortInlineBrTarget=>1, System.Reflection.Emit.OperandType.ShortInlineI=>1, System.Reflection.Emit.OperandType.ShortInlineVar=>1,
      System.Reflection.Emit.OperandType.InlineVar=>2, System.Reflection.Emit.OperandType.InlineI8=>8, System.Reflection.Emit.OperandType.InlineR=>8, System.Reflection.Emit.OperandType.InlineSwitch=>-1, _=>4 };
      bool tok = oc.OperandType is System.Reflection.Emit.OperandType.InlineMethod or System.Reflection.Emit.OperandType.InlineField or System.Reflection.Emit.OperandType.InlineType or System.Reflection.Emit.OperandType.InlineTok or System.Reflection.Emit.OperandType.InlineString;
      bool show = tok || oc.Name.StartsWith("ldc.i4");
      int key = oc.Size==2 ? (0xFE00 | (oc.Value & 0xFF)) : (oc.Value & 0xFF); r[key]=(oc.Name,sz,tok,show); }
    return r; } }
