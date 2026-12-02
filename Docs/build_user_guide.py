"""
Task 8: builds the 3-page Bank Staff User Guide PDF using real screenshots
taken from the application running in Visual Studio.
"""
import base64

def b64img(path):
    with open(path, "rb") as f:
        return base64.b64encode(f.read()).decode()

s1 = b64img("screenshots/01_customer_everyday_account.png")
s2 = b64img("screenshots/02_customer_investment_account.png")
s3 = b64img("screenshots/03_transfer_dialog_filled.png")
s4 = b64img("screenshots/04_transfer_successful.png")
s5 = b64img("screenshots/05_transfer_error.png")

html_doc = f"""<!doctype html>
<html>
<head>
<meta charset="utf-8">
<title>Bank4U User Guide</title>
<style>
  body {{ font-family: 'Segoe UI', Arial, sans-serif; color:#1a1a1a; margin: 0; font-size: 13px; }}
  .page {{ padding: 28px 44px; page-break-after: always; }}
  .page:last-child {{ page-break-after: avoid; }}
  .header {{ display:flex; align-items:center; justify-content:space-between; border-bottom: 3px solid #0B1D3A; padding-bottom: 8px; margin-bottom: 14px; }}
  .header h1 {{ color:#0B1D3A; font-size: 20px; margin: 0; }}
  .header span {{ color:#888; font-size: 11px; }}
  h2 {{ color:#0B1D3A; font-size: 16px; margin: 0 0 8px 0; }}
  p, li {{ line-height: 1.45; margin: 4px 0; }}
  ol {{ margin: 6px 0; padding-left: 20px; }}
  .shots {{ display:flex; gap: 14px; margin: 10px 0; }}
  .shots img {{ max-width: 100%; border: 1px solid #ccc; border-radius: 4px; }}
  .shot-wide img {{ max-width: 100%; border: 1px solid #ccc; border-radius: 4px; }}
  .caption {{ text-align:center; color:#777; font-size: 10.5px; margin-top: 2px; }}
  .col {{ flex: 1; }}
  table {{ border-collapse: collapse; width: 100%; margin-top: 8px; font-size: 11.5px; }}
  th, td {{ border: 1px solid #ccc; padding: 6px 8px; text-align: left; vertical-align: top; }}
  th {{ background:#0B1D3A; color:#fff; }}
  .tip {{ background:#F4F6F9; border-left: 4px solid #0B1D3A; padding: 8px 12px; margin-top: 10px; font-size: 11.5px; }}
</style>
</head>
<body>

<div class="page">
  <div class="header"><h1>Bank4U &mdash; Bank Staff User Guide</h1><span>Page 1 of 3</span></div>
  <h2>1. Creating a Customer With Multiple Accounts</h2>
  <ol>
    <li>From the main dashboard, click <b>Manage Customers</b>, then <b>Add</b>. Enter the customer's number, name and contact details and tick <b>Bank Staff</b> only if this customer is a staff member entitled to the 50% fee discount. Click <b>Save</b>, then <b>Close</b>.</li>
    <li>Select the new customer from the <b>LOGGED IN AS</b> dropdown on the main dashboard.</li>
    <li>Click <b>Add New Account</b>. Choose the account type (Everyday, Investment, or Omni), enter the opening balance, and fill in the extra fields that appear for that type (interest rate, overdraft limit, failed-transaction fee). Click <b>Add</b>.</li>
    <li>Repeat step 3 for as many accounts as the customer needs. Each one appears in the <b>SELECT ACCOUNT</b> list immediately.</li>
  </ol>
  <div class="shots">
    <div class="col"><img src="data:image/png;base64,{s1}"><div class="caption">Customer with an Everyday Account open</div></div>
    <div class="col"><img src="data:image/png;base64,{s2}"><div class="caption">The same customer's second account (Investment), both listed together</div></div>
  </div>
  <div class="tip">Tip: the account list on the left always shows every account that belongs to the currently selected customer, so you can confirm a new account was attached correctly straight away.</div>
</div>

<div class="page">
  <div class="header"><h1>Bank4U &mdash; Bank Staff User Guide</h1><span>Page 2 of 3</span></div>
  <h2>2. Performing a Successful Transfer</h2>
  <ol>
    <li>With the customer selected, click <b>Transfer Between</b>.</li>
    <li>Choose the <b>Source Account</b> and <b>Destination Account</b> from the dropdowns &mdash; these only ever list that customer's own accounts, so it is not possible to pick an account that does not exist or belongs to someone else.</li>
    <li>Enter the <b>Amount</b> and click <b>Transfer</b>.</li>
    <li>If the transfer succeeds, the dialog closes automatically and the result appears in the <b>Transaction History</b> panel on the dashboard.</li>
  </ol>
  <div class="shot-wide"><img src="data:image/png;base64,{s3}"><div class="caption">Transferring $200 from the Investment Account to the Everyday Account</div></div>
  <div class="shot-wide" style="margin-top:10px;"><img src="data:image/png;base64,{s4}"><div class="caption">Source account balance updates immediately (600 &rarr; 400) and "Transfer Successful" is logged in the Transaction History</div></div>
</div>

<div class="page">
  <div class="header"><h1>Bank4U &mdash; Bank Staff User Guide</h1><span>Page 3 of 3</span></div>
  <h2>3. Understanding Error Messages</h2>
  <p>If a transfer cannot go ahead, the dialog stays open and shows the reason in red instead of closing. No money moves and the destination account is never touched.</p>
  <div class="shot-wide"><img src="data:image/png;base64,{s5}"><div class="caption">Everyday Account has no overdraft, so a transfer larger than the balance is rejected before anything is deducted</div></div>

  <p style="margin-top:14px;">The exact wording depends on the account type and why it failed:</p>
  <table>
    <tr><th>Account type</th><th>When you'll see this</th><th>What happens</th></tr>
    <tr><td>Everyday</td><td>Amount requested is more than the current balance</td><td>Transfer is rejected. No fee is charged &mdash; Everyday accounts have no overdraft and no transaction fees.</td></tr>
    <tr><td>Investment</td><td>Amount requested is more than the current balance (no overdraft allowed)</td><td>Transfer is rejected and the account's failed-transaction fee is deducted from the source account (halved automatically for Bank Staff).</td></tr>
    <tr><td>Omni</td><td>Amount requested is more than the balance plus the account's overdraft limit</td><td>Transfer is rejected and the account's failed-transaction fee is deducted from the source account (halved automatically for Bank Staff).</td></tr>
  </table>
  <div class="tip">Tip: a failed transfer never moves any money and never touches the destination account &mdash; the only balance that can change on a failed attempt is the source account being charged its own failed-transaction fee, where one applies.</div>
</div>

</body>
</html>
"""

with open("Bank4U_UserGuide_20231990_Keyur.html", "w", encoding="utf-8") as f:
    f.write(html_doc)

print("Wrote Bank4U_UserGuide_20231990_Keyur.html")
