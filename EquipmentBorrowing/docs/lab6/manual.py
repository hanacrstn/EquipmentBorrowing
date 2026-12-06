"""Supervised desktop checks using the private server owned by run.py."""
import json
import subprocess
import time
from urllib.request import Request, urlopen

def observe(root, pg, flags, db, env):
    url = "http://127.0.0.1:" + env["LAB6_API_PORT"]
    env = dict(env, EQUIPMENT_BORROWING_API_URL=url)
    psql = [pg / "psql", *flags, "-d", db, "-v", "ON_ERROR_STOP=1"]
    def reset():
        subprocess.run([*psql, "-f", root / "docs/lab5/reset-test-data.sql"], check=True)
    def api():
        proc = subprocess.Popen(["dotnet", root / "src/EquipmentBorrowing.Api/bin/Debug/net10.0/EquipmentBorrowing.Api.dll",
                                 "--urls", url], env=env, stdout=subprocess.DEVNULL)
        try:
            for _ in range(80):
                try:
                    with urlopen(url + "/openapi/v1.json", timeout=1) as response:
                        document = json.load(response)
                    print("OpenAPI:", sum(len(p) for p in document["paths"].values()), "operations")
                    return proc
                except OSError:
                    time.sleep(.25)
            raise RuntimeError("API startup timed out")
        except BaseException:
            proc.terminate()
            proc.wait()
            raise
    def desktop():
        return subprocess.Popen([root / "src/EquipmentBorrowing.Desktop/bin/Debug/net10.0/EquipmentBorrowing.Desktop.exe"], env=env)
    def close(proc):
        if proc is not None and proc.poll() is None:
            proc.terminate()
            proc.wait()
    def snapshot():
        return [subprocess.check_output([*psql, "-Atc", f'select json_agg(t order by t."Id") from "{table}" t'],text=True)
                for table in ("Students", "Equipment", "Borrowings")]
    reset()
    before = snapshot()
    server = api()
    window = None
    try:
        window = desktop()
        input("MA6-01: Wait for Catalog to show seven items. Press Enter to delay the next catalog request.")
        lock = subprocess.Popen([*psql, "-c", 'begin; lock table "Equipment" in access exclusive mode; select pg_sleep(10); commit;'],stdout=subprocess.DEVNULL)
        time.sleep(.7)
        print("Click Load catalog now. Move the window and switch sections while waiting. Record what you see.",flush=True)
        lock.wait()
        input("After the catalog loads, press Enter to stop the API.")
        close(server)
        input("Click Refresh records and reconnect. Record the exact message and whether the window responds. Press Enter to restore the API.")
        server = api()
        input("Click Refresh records and reconnect. Verify seven items and record feedback text and colour. Press Enter for MA6-02.")
        print("MA6-01 fresh PostgreSQL rows unchanged:", snapshot() == before)
        close(window)
        reset()
        with urlopen(url + "/api/v1/equipment") as r:
            items = json.load(r)
            print("Desktop closed. GET equipment:", r.status, len(items), "rows")
        camera = next(x for x in items if x["equipmentCode"] == "EQ-001")
        window = desktop()
        input("MA6-02: In Catalog, locate Camera. Press Enter to edit it with the separate HTTP client.")
        req = Request(url + "/api/v1/equipment/" + str(camera["id"]), method="PUT",
                      headers={"Content-Type":"application/json"},data=json.dumps(
                          {"equipmentCode":"EQ-001","name":"Camera MA6","description":"Independent edit"}).encode())
        with urlopen(req) as r:
            print("Independent PUT:", r.status, json.load(r))
        subprocess.run([*psql,"-c", """select "Identifier","Name","IsAvailable" from "Equipment" where "Identifier"='EQ-001'"""],check=True)
        input("Click Refresh records and reconnect. Record the name and availability. Capture the window. Press Enter to close the demonstration.")
    finally:
        close(window)
        close(server)
