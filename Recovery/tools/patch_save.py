#!/usr/bin/env python3
"""Patch the editor play-mode save (DemoSaveFile.es3, plain JSON) to jump to a later point for smoke tests.

  patch_save.py --paid 100            # room 0 PaidTicketCount (code ticket due at HandOutScan, demo ends at 150)
  patch_save.py --bills 500           # Bills balance
  patch_save.py --show                # print the fields without changing anything

The original is copied to Recovery/probe/save-before-patch-<time>/ first.

--paid only moves the paid count, so TicketRoom.CheckEveryTicketIsAccountedFor logs
"The piles gave out N tickets, but M are in the room and P were paid." on every save after a jump:
expected for a patched save, not a gameplay bug.
"""
import argparse, json, os, shutil, time

SAVE_DIR = os.path.expanduser("~/Library/Application Support/DefaultCompany/ExportedProject")
SAVE = os.path.join(SAVE_DIR, "DemoSaveFile.es3")
BACKUP_ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "probe")


def bf(name):
    return f"<{name}>k__BackingField"


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--paid", type=int)
    ap.add_argument("--bills", type=int)
    ap.add_argument("--show", action="store_true")
    a = ap.parse_args()

    with open(SAVE, encoding="utf-8") as f:
        data = json.load(f)
    p = data["progress"]["value"]
    room = p[bf("TicketRooms")][bf("Rooms")][0]
    bills = next(c for c in p[bf("Currencies")][bf("CurrenciesList")] if c[bf("Id")] == 0)
    frags = p[bf("Vault")][bf("Fragments")]

    def show(tag):
        print(f"{tag}: paid={room[bf('PaidTicketCount')]} bills={bills[bf('Amount')]} "
              f"fragments={[(f[bf('HandOutScan')], f[bf('IsHandedOut')], f[bf('IsFound')]) for f in frags]}")

    show("before")
    if a.show or (a.paid is None and a.bills is None):
        return
    backup = os.path.normpath(os.path.join(BACKUP_ROOT, time.strftime("save-before-patch-%H%M%S")))
    os.makedirs(backup)
    for n in os.listdir(SAVE_DIR):
        if n.endswith(".es3"):
            shutil.copy2(os.path.join(SAVE_DIR, n), backup)
    print("backup:", backup)
    if a.paid is not None:
        room[bf("PaidTicketCount")] = a.paid
    if a.bills is not None:
        bills[bf("Amount")] = a.bills
    with open(SAVE, "w", encoding="utf-8") as f:
        json.dump(data, f, ensure_ascii=False)
    show("after")


if __name__ == "__main__":
    main()
