"""
Task 7: builds a static HTML documentation report from the /// XML doc
comments already written on BankSprint1.Controllers.CustomerController.
There is no .NET SDK available in this environment to run a real tool
such as DocFX, so this script parses the same XML tags (<summary>,
<param>, <returns>, <exception>) directly out of the .cs source and
lays them out the same way a generated API reference page would.
"""
import re
import html as htmllib

SOURCE = "../BankSprint1/Controllers/CustomerController.cs"
OUT_HTML = "CustomerController_Documentation.html"

with open(SOURCE, "r", encoding="utf-8") as f:
    lines = f.readlines()

class_summary = []
methods = []

i = 0
n = len(lines)

def strip_doc_prefix(line):
    return re.sub(r"^\s*///\s?", "", line.rstrip("\n"))

while i < n:
    line = lines[i]
    if line.strip().startswith("///"):
        # collect the whole contiguous doc-comment block
        block = []
        while i < n and lines[i].strip().startswith("///"):
            block.append(strip_doc_prefix(lines[i]))
            i += 1
        # skip blank lines / attributes between the doc block and the declaration
        j = i
        while j < n and (lines[j].strip() == "" or lines[j].strip().startswith("[")):
            j += 1
        decl_line = lines[j].strip() if j < n else ""

        full = "\n".join(block)
        summary_match = re.search(r"<summary>(.*?)</summary>", full, re.S)
        summary = summary_match.group(1).strip() if summary_match else ""
        summary = htmllib.unescape(re.sub(r"\s*\n\s*", " ", summary).strip())

        params = re.findall(r'<param name="([^"]+)">(.*?)</param>', full, re.S)
        params = [(p, htmllib.unescape(re.sub(r"\s*\n\s*", " ", t).strip())) for p, t in params]

        returns_match = re.search(r"<returns>(.*?)</returns>", full, re.S)
        returns = htmllib.unescape(re.sub(r"\s*\n\s*", " ", returns_match.group(1)).strip()) if returns_match else ""

        exc_match = re.findall(r'<exception cref="([^"]+)">(.*?)</exception>', full, re.S)
        exceptions = [(c, htmllib.unescape(re.sub(r"\s*\n\s*", " ", t).strip())) for c, t in exc_match]

        if decl_line.startswith("public class") or decl_line.startswith("public partial class"):
            class_summary.append(summary)
        elif decl_line.startswith("public ") or decl_line.startswith("private "):
            # trim a trailing { to just show the signature
            sig = decl_line.rstrip("{").strip()
            methods.append({
                "signature": sig,
                "summary": summary,
                "params": params,
                "returns": returns,
                "exceptions": exceptions,
                "is_private": decl_line.startswith("private "),
            })
        i = j
    else:
        i += 1

def esc(s):
    return htmllib.escape(s, quote=False)

rows = []
for m in methods:
    visibility = "private helper" if m["is_private"] else "public"
    params_html = ""
    if m["params"]:
        params_html = "<ul class=\"params\">" + "".join(
            f"<li><code>{esc(p)}</code> &mdash; {esc(t)}</li>" for p, t in m["params"]
        ) + "</ul>"
    returns_html = f"<p class=\"returns\"><strong>Returns:</strong> {esc(m['returns'])}</p>" if m["returns"] else ""
    exc_html = ""
    if m["exceptions"]:
        exc_html = "<p class=\"throws\"><strong>Throws:</strong></p><ul class=\"throws-list\">" + "".join(
            f"<li><code>{esc(c)}</code> &mdash; {esc(t)}</li>" for c, t in m["exceptions"]
        ) + "</ul>"

    rows.append(f"""
    <div class="method">
      <div class="method-sig"><span class="badge">{visibility}</span><code>{esc(m['signature'])}</code></div>
      <p class="summary">{esc(m['summary'])}</p>
      {params_html}
      {returns_html}
      {exc_html}
    </div>
    """)

class_summary_text = esc(" ".join(class_summary))

html_doc = f"""<!doctype html>
<html>
<head>
<meta charset="utf-8">
<title>Bank4U API Documentation - CustomerController</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; background:#fff; color:#1a1a1a; max-width: 900px; margin: 40px auto; padding: 0 24px; }}
  h1 {{ color:#0B1D3A; border-bottom: 3px solid #0B1D3A; padding-bottom: 10px; }}
  .namespace {{ color:#777; font-size: 14px; margin-top: -8px; }}
  .class-summary {{ background:#F4F6F9; border-left: 4px solid #0B1D3A; padding: 14px 18px; margin: 20px 0 30px 0; }}
  .method {{ border-bottom: 1px solid #ddd; padding: 18px 0; }}
  .method:last-child {{ border-bottom: none; }}
  .method-sig {{ font-size: 15px; margin-bottom: 6px; }}
  .method-sig code {{ background:#0B1D3A; color:#fff; padding: 4px 10px; border-radius: 4px; font-size: 13px; }}
  .badge {{ display:inline-block; background:#B38600; color:#fff; font-size:10px; text-transform:uppercase; padding:2px 8px; border-radius:10px; margin-right:10px; vertical-align:middle; }}
  .summary {{ margin: 8px 0; color:#333; }}
  ul.params, ul.throws-list {{ margin: 4px 0 10px 0; padding-left: 20px; }}
  ul.params li, ul.throws-list li {{ margin: 3px 0; font-size: 14px; }}
  code {{ font-family: Consolas, monospace; }}
  .returns, .throws {{ font-size: 14px; margin: 6px 0 2px 0; }}
  .generated-note {{ font-size: 12px; color:#999; margin-top: 40px; border-top: 1px solid #eee; padding-top: 10px; }}
</style>
</head>
<body>
  <h1>CustomerController</h1>
  <div class="namespace">Namespace: BankSprint1.Controllers</div>
  <div class="class-summary">{class_summary_text}</div>

  {''.join(rows)}

  <div class="generated-note">
    Generated from the /// XML documentation comments in CustomerController.cs
    (Bank4U, Sprint 3, Assessment 3 Task 7). Student 20231990, Keyur.
  </div>
</body>
</html>
"""

with open(OUT_HTML, "w", encoding="utf-8") as f:
    f.write(html_doc)

print(f"Parsed {len(methods)} documented members.")
print(f"Wrote {OUT_HTML}")
