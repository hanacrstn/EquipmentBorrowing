"""Run from the solution folder. Each invocation owns its PostgreSQL cluster."""
import os
import pathlib
import sys
import socket
import subprocess
import tempfile
import time

root = pathlib.Path(__file__).resolve().parents[2]
pg = pathlib.Path(os.environ.get("PGBIN", r"C:\Program Files\PostgreSQL\18\bin"))
env = os.environ.copy()

def free_port():
    with socket.socket() as sock:
        sock.bind(("127.0.0.1", 0))
        return str(sock.getsockname()[1])

def run(*args):
    subprocess.run(args, cwd=root, env=env, check=True)

port = free_port()
db = "equipment_borrowing_lab5_test"
flags = ["-h", "127.0.0.1", "-p", port, "-U", "lab6"]
env.update(LAB6_ROOT=str(root), LAB6_PORT=port, LAB6_API_PORT=free_port(),
           EQUIPMENT_BORROWING_DB=f"Host=127.0.0.1;Port={port};Database={db};Username=lab6;Pooling=false;Timeout=3")
run("dotnet", "build", "EquipmentBorrowing.slnx", "-m:1", "-p:NuGetAudit=false")
results = root / "TestResults"
results.mkdir(exist_ok=True)
with tempfile.TemporaryDirectory(prefix="lab6-", dir=results) as temp:
    data = pathlib.Path(temp) / "data"
    run(pg / "initdb", "-D", data, "-U", "lab6", "-A", "trust", "--encoding=UTF8", "--no-locale")
    with open(pathlib.Path(temp) / "server.log", "w") as log:
        server = subprocess.Popen([pg / "postgres", "-D", data, "-p", port, "-h", "127.0.0.1"], stdout=log, stderr=log)
        try:
            for _ in range(120):
                if server.poll() is not None:
                    raise RuntimeError("Private PostgreSQL process exited")
                if subprocess.run([pg / "pg_isready", *flags], stdout=subprocess.DEVNULL).returncode == 0:
                    break
                time.sleep(.25)
            run(pg / "createdb", *flags, db)
            run("dotnet", "ef", "database", "update", "--project", "src/EquipmentBorrowing.Infrastructure",
                "--startup-project", "src/EquipmentBorrowing.Api", "--no-build")
            if "--manual" in sys.argv:
                from manual import observe
                observe(root, pg, flags, db, env)
            else:
                run("dotnet", "test", "tests/EquipmentBorrowing.Tests", "--no-build", "--logger",
                    "trx;LogFileName=lab6.trx", "--results-directory", str(root / "TestResults"))
        finally:
            if server.poll() is None:
                run(pg / "pg_ctl", "-D", data, "-m", "fast", "-w", "stop")
            server.wait()
