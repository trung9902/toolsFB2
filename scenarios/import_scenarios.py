"""Import scenarios/test_scenarios.json into LushCare's interact.sqlite.

Usage (close LushCare first):
    python scenarios/import_scenarios.py path/to/bin/Debug/net48/interact/interact.sqlite
Existing scenarios with the same name are skipped. A .bak copy of the database is made first.
Placeholders like THAY_UID_O_DAY must be edited in the app before running those scenarios.
"""
import json, shutil, sqlite3, sys, pathlib

db = pathlib.Path(sys.argv[1])
data = json.loads((pathlib.Path(__file__).parent / "test_scenarios.json").read_text(encoding="utf-8"))
shutil.copy(db, str(db) + ".bak")
c = sqlite3.connect(db)
for t in data["tuong_tac"]:
    if not c.execute("select 1 from Tuong_Tac where TenTuongTac=?", (t["name"],)).fetchone():
        c.execute("insert into Tuong_Tac(TenTuongTac,MoTa) values(?,?)", (t["name"], t["mota"]))
stt = c.execute("select coalesce(max(STT),0) from Kich_Ban").fetchone()[0]
added = 0
for s in data["scenarios"]:
    if c.execute("select 1 from Kich_Ban where TenKichBan=?", (s["name"],)).fetchone():
        continue
    stt += 1
    kid = c.execute("insert into Kich_Ban(TenKichBan,CauHinh,STT) values(?,?,?)",
                    (s["name"], json.dumps(s["config"]), stt)).lastrowid
    for n, a in enumerate(s["actions"], 1):
        tid = c.execute("select Id_TuongTac from Tuong_Tac where TenTuongTac=?", (a["action"],)).fetchone()[0]
        c.execute("insert into Hanh_Dong(Id_KichBan,Id_TuongTac,TenHanhDong,CauHinh,STT) values(?,?,?,?,?)",
                  (kid, tid, a["name"], json.dumps(a["config"], ensure_ascii=False), n))
    added += 1
c.commit()
print("added", added, "scenarios")
