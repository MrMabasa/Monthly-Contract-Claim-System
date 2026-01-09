# Quick Test - 5 Minutes to Verify Everything

## Step 1: Run the Application (30 seconds)
1. Double-click `Contract Monthly Claim System.sln` to open in Visual Studio
2. Press `F5` to run
3. **Look for**: 4 tabs at the top (Lecturer, Coordinator, Manager, **HR Dashboard**)

---

## Step 2: Test Auto-Calculation (1 minute)

**In Lecturer Dashboard tab:**

1. Type in "Hours" field: `25`
2. Type in "Rate" field: `500`
3. **Watch**: Total Payment updates automatically (no button click needed!) ✅
4. **See**: Total turns blue when valid ✅

**Test Validation:**
- Type `300` in Hours → See yellow warning ✅
- Type `abc` in Hours → See red error ✅
- Type `15000` in Rate → See yellow warning ✅

---

## Step 3: Submit a Claim (1 minute)

1. Fill in:
   - Lecturer Name: `Test Lecturer`
   - Module: `PROG6212`
   - Hours: `25`
   - Rate: `500`

2. Click "Upload Supporting Documents" → Select 1-2 test files
3. **See**: Message showing file names and sizes ✅

4. Click "Submit Claim"
5. **See**: Confirmation dialog with all details ✅
6. Click "Yes"
7. **See**: Success message ✅
8. **See**: Claim appears in grid with "Supporting Documents" column ✅

---

## Step 4: Test Coordinator Automation (1 minute)

1. Go to **Programme Coordinator** tab
2. Select the claim you just submitted
3. Click "Approve"
4. **See**: Validation check runs automatically ✅
5. **See**: Confirmation dialog ✅
6. Click "Yes"
7. **See**: Success message ✅
8. **Check**: Claim now appears in Manager tab ✅

---

## Step 5: Test Manager Automation (1 minute)

1. Go to **Academic Manager** tab
2. Select the claim
3. Click "Approve"
4. **See**: Final approval confirmation ✅
5. Click "Yes"
6. **See**: Success message ✅
7. **Check**: Claim now appears in HR Dashboard ✅

---

## Step 6: Test HR Features (1 minute)

1. Go to **HR Dashboard** tab (4th tab)
2. **See**: Your approved claim is listed ✅
3. **See**: Summary shows count and total ✅

4. Click "Generate Payment Report"
5. **See**: Save dialog appears ✅
6. Save the file
7. **Open file**: See formatted report with totals ✅

8. Click "Export to CSV"
9. Save the file
10. **Open in Excel**: See properly formatted data ✅

11. Click "View All Lecturers"
12. **See**: List of all lecturers ✅

---

## ✅ Success Indicators

If you see all of these, everything is working:

- [x] Total auto-calculates as you type
- [x] Fields turn red/yellow for validation
- [x] Confirmation dialogs before actions
- [x] Success messages after actions
- [x] HR Dashboard tab exists
- [x] Report generation works
- [x] CSV export works
- [x] Supporting Documents column visible everywhere
- [x] Files saved in Attachments folder

---

## 🎯 Key Features to Demonstrate

For your presentation, make sure to show:

1. **Auto-calculation** - Type and watch total update
2. **Validation** - Enter invalid data, see colors change
3. **Workflow** - Submit → Coordinator → Manager → HR
4. **HR Dashboard** - Show all approved claims
5. **Report Generation** - Generate and show report
6. **CSV Export** - Export and open in Excel
7. **Supporting Documents** - Show files in grid column

---

## 📸 Screenshots to Take

1. Lecturer tab with validation (red/yellow fields)
2. Auto-calculation working
3. Confirmation dialog
4. HR Dashboard with data
5. Generated report file
6. CSV file in Excel
7. Supporting Documents column

---

**Total Test Time: ~5 minutes**

If everything above works, you're ready for submission! 🎉

