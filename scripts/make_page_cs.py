import sys
html = open(sys.argv[1], encoding='utf-8').read()
cs = ('// Generated from page/index.html by make_page_cs.py. Edit the HTML, not this file.\n'
      'namespace QudRepTracker\n{\n    public static class RepTrackerPage\n    {\n'
      '        public const string Html = @"' + html.replace('"', '""') + '";\n    }\n}\n')
open(sys.argv[2], 'w', encoding='utf-8').write(cs)
