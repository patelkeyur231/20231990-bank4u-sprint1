"""
Assembles the Sprint 3 Planning PDF: Gherkin scenarios, updated UML class
diagram, Class Extensions Report, UI wireframes/sitemap, and the JSON
persistence sequence diagram - the five items the submission checklist
asks to be grouped into one Planning PDF.
"""
import base64
import html as htmllib
import markdown as md

def b64img(path):
    with open(path, "rb") as f:
        return base64.b64encode(f.read()).decode()

def esc(s):
    return htmllib.escape(s)

with open("Gherkin/IntraAccountTransfer.feature", "r", encoding="utf-8") as f:
    gherkin_text = f.read()

with open("ClassExtensionsReport.md", "r", encoding="utf-8") as f:
    class_ext_md = f.read()
# Drop the top H1 (we render our own section header) and convert the rest.
class_ext_body = "\n".join(class_ext_md.splitlines()[1:])
class_ext_html = md.markdown(class_ext_body)

uml_b64 = b64img("uml_class_diagram.png")
sitemap_b64 = b64img("sitemap.png")
wireframes_b64 = b64img("wireframes.png")
sequence_b64 = b64img("sequence_diagram.png")

html_doc = f"""<!doctype html>
<html>
<head>
<meta charset="utf-8">
<title>Bank4U Sprint 3 - Planning Document</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; color:#1a1a1a; margin: 0; }}
  .cover {{ height: 100vh; display:flex; flex-direction:column; justify-content:center; align-items:center; text-align:center; page-break-after: always; }}
  .cover h1 {{ color:#0B1D3A; font-size: 42px; margin-bottom: 6px; }}
  .cover h2 {{ color:#444; font-weight: normal; font-size: 20px; margin-top: 0; }}
  .cover p {{ color:#777; margin-top: 60px; font-size: 14px; }}
  section {{ padding: 30px 50px; page-break-before: always; }}
  section.gherkin-section {{ padding: 30px 22px; }}
  h1.section-title {{ color:#0B1D3A; border-bottom: 3px solid #0B1D3A; padding-bottom: 10px; font-size: 26px; }}
  pre.gherkin {{ background:#F4F6F9; border:1px solid #ccc; border-radius:6px; padding: 16px 16px; font-family: Consolas, monospace; font-size: 9.5px; line-height: 1.5; white-space: pre-wrap; word-break: break-word; }}
  img.diagram {{ max-width: 100%; display:block; margin: 20px auto; border: 1px solid #ddd; }}
  .figure-caption {{ text-align:center; color:#777; font-size: 12px; margin-top: -10px; margin-bottom: 20px; }}
  .figure {{ page-break-inside: avoid; }}
  p, li {{ line-height: 1.5; font-size: 14px; }}
  h2, h3 {{ color:#0B1D3A; }}
</style>
</head>
<body>

<div class="cover">
  <h1>Bank4U</h1>
  <h2>Sprint 3 Planning Document</h2>
  <h2>Intra-Account Transfers, Bank Staff Discounts &amp; JSON Persistence</h2>
  <p>Student: Keyur &nbsp;|&nbsp; Student ID: 20231990 &nbsp;|&nbsp; Course: IT7742<br>
  Assessment 3 (Sprint 3): Data Persistence &amp; Final Delivery</p>
</div>

<section class="gherkin-section">
  <h1 class="section-title">1. Gherkin Scenarios (Task 1)</h1>
  <p>These scenarios cover only the new Sprint 3 behaviour - intra-account transfers and how the Bank Staff fee discount applies to a failed transfer. Plain Deposit/Withdraw rules and basic input validation are already covered by the Sprint 2 MSTest suite and are deliberately not repeated here.</p>
  <pre class="gherkin">{esc(gherkin_text)}</pre>
</section>

<section>
  <h1 class="section-title">2. Updated UML Class Diagram (Task 3)</h1>
  <p>Extends the Sprint 2 diagram with the Sprint 3 additions: <code>PerformTransfer</code> on Customer; <code>AddNewAccount</code>, <code>TransferFunds</code>, <code>SaveToFile</code>, and <code>LoadFromFile</code> on CustomerController; the Customer-Account relationship updated to reflect that it is now a dynamic one-to-many relationship (accounts can be added at runtime); and a new dashed edge showing that TransferFunds delegates to Customer.</p>
  <div class="figure">
  <img class="diagram" src="data:image/png;base64,{uml_b64}">
  <div class="figure-caption">Figure 1: Updated UML Class Diagram (Sprint 3 additions highlighted in the Customer and CustomerController tables)</div>
  </div>
</section>

<section>
  <h1 class="section-title">3. Class Extensions Report (Task 3)</h1>
  {class_ext_html}
</section>

<section>
  <h1 class="section-title">4. UI Wireframes and Sitemap (Task 4)</h1>
  <p>The sitemap below shows how the two new Sprint 3 screens, TransferForm and AddAccountForm, fit into the existing navigation flow from MainForm. It was produced before building the actual high-fidelity Forms, to confirm the navigation and the controls each screen would need.</p>
  <div class="figure">
  <img class="diagram" src="data:image/png;base64,{sitemap_b64}">
  <div class="figure-caption">Figure 2: Form-level navigation sitemap, including the two new Sprint 3 screens</div>
  </div>

  <p>The two low-fidelity wireframes below were sketched before coding to confirm the Transfer screen's Source/Destination ComboBox layout (so the user can only ever pick an account that genuinely exists) and the type-driven show/hide behaviour of the account-specific fields on the Add Account screen.</p>
  <div class="figure">
  <img class="diagram" src="data:image/png;base64,{wireframes_b64}">
  <div class="figure-caption">Figure 3: Wireframes - TransferForm and AddAccountForm</div>
  </div>
</section>

<section>
  <h1 class="section-title">5. JSON Persistence Sequence Diagram (Task 5)</h1>
  <p>Shows both directions of the Sprint 3 persistence feature: the Save flow, triggered automatically by <code>MainForm_FormClosing</code>, and the Load flow, triggered automatically by <code>MainForm_Load</code>, including where the <code>[JsonDerivedType]</code>/<code>[JsonConstructor]</code> attributes do the polymorphic type-restoration work.</p>
  <div class="figure">
  <img class="diagram" src="data:image/png;base64,{sequence_b64}">
  <div class="figure-caption">Figure 4: Controller &rarr; JSON Serializer &rarr; local file, for both Save and Load</div>
  </div>
</section>

</body>
</html>
"""

with open("Bank4U_Sprint3_PlanningDocument.html", "w", encoding="utf-8") as f:
    f.write(html_doc)

print("Wrote Bank4U_Sprint3_PlanningDocument.html")
