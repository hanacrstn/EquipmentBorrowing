# Lab 6 human verification and submission

**Observers:** Wendell Hope Pasquil and Hannah Christine Rapal. One person can operate the app while the other records the observations. Write the name of whoever actually observed each check.

## Start the supervised run

1. Open GitHub Desktop and choose the working copy containing the `lab6-verification` branch. In **Repository → Show in Explorer**, open the inner **EquipmentBorrowing** folder. You should see **EquipmentBorrowing.slnx**, **docs**, **src** and **tests**.
2. Click the File Explorer address bar, type `powershell`, and press Enter.
3. Run `python docs/lab6/run.py --manual`. Leave PowerShell open. The helper builds the app, creates a disposable PostgreSQL cluster, applies the migration, seeds it, and opens the desktop. If PostgreSQL is installed elsewhere, set `$env:PGBIN` to its bin folder first. See the README for prerequisites.
4. Let the helper manage its API and database. Every **Press Enter** prompt is in the PowerShell window. Perform the requested desktop action first.

## MA6-01 — Responsiveness, outage and recovery

1. Open **Catalog**. Wait until seven items appear. In PowerShell press Enter. The helper holds the equipment table for ten seconds to delay the HTTP response.
2. Immediately click **Load catalog**. While it loads, drag the window and switch away from Catalog and back. Record what the loading text said, whether the window responded, and whether the seven rows returned.
3. Press Enter in PowerShell to stop the private API. Click **Refresh records and reconnect**. Record the exact feedback and its colour.
4. Press Enter to restore the API, then click **Refresh records and reconnect** again. Record the feedback, colour and row count. Take a screenshot if it helps show an unexpected result.
5. Press Enter to move on. The helper closes the desktop and resets the fixture.

## MA6-02 — Independent API and cross-client refresh

1. Read the PowerShell output from the API-only request. Record its status and row count. The OpenAPI operation count appears at API startup. The automated OpenAPI test compares the methods, schemas and statuses with the Lab 5 contract.
2. In the reopened desktop, find **Camera** under **Catalog**. Press Enter in PowerShell to update it using an independent HTTP client.
3. Record the PUT status and fresh PostgreSQL readback printed in the terminal. Click **Refresh records and reconnect** in the desktop. Record the displayed name and availability for EQ-001. The expected new name is **Camera MA6** and it should still be unavailable.
4. Save a screenshot with **Win + Shift + S** in `docs/lab6/evidence/ma6-02.png`. Press Enter in PowerShell to close the disposable environment.
5. Inspect `src/EquipmentBorrowing.Desktop/App.axaml.cs` and `EquipmentBorrowing.Desktop.csproj` in that same project folder. Record how the desktop obtains its API client and whether it references Infrastructure or PostgreSQL directly.

## Record both outcomes here

| Check | Date and observer | Actual observations and evidence | Result |
|---|---|---|---|
| MA6-01 | [12/06/2026] — [Wendell-Pasquil] | I could switch tabs while the catalog was loading. When I switched tabs, loading appeared to stop. During the outage, the app displayed “No HTTP response from the API. Check the connection and refresh before retrying.” After the API was restored, I refreshed again and saw “Records refreshed” in green. Final row count: not recorded. | Partially verified. I observed outage feedback and recovery. Whether loading finished after I switched tabs remains unconfirmed. |
| MA6-02 | [12/06/2026] — [Hannah-Rapal] | After refreshing the desktop catalog, I saw the item name “Camera MA6” and the availability “Unavailable”. HTTP status/count, SQL readback, and dependency findings: not recorded. Screenshot path: `evidence/ma6-02.png`. | Partially verified. The refreshed desktop showed the updated values. |

![MA6-02 desktop catalog showing Camera MA6 as Unavailable](evidence/ma6-02.png)

