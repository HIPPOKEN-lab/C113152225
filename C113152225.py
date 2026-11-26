import json
import os
from datetime import datetime

DATA_FILE = "dispatch_records.json"

# 預設範例資料（第一次執行時會自動建立檔案）
DEFAULT_RECORDS = [
    {
        "id": "F20261101-01",
        "datetime": "2026-11-01 08:15",
        "station": "中正分隊",
        "truck": "水箱車11",
        "type": "住宅火警",
        "location": "中正區忠孝東路一段100號",
        "status": "已返隊",
    },
    {
        "id": "F20261105-02",
        "datetime": "2026-11-05 19:22",
        "station": "大安分隊",
        "truck": "救助車61",
        "type": "車禍救助",
        "location": "大安區和平東路二段",
        "status": "已返隊",
    },
    {
        "id": "F20261120-03",
        "datetime": "2026-11-20 16:50",
        "station": "北投分隊",
        "truck": "水庫車21",
        "type": "山域搜救",
        "location": "北投區陽明山竹子湖路",
        "status": "執勤中",
    },
]


def load_records():
    """從 JSON 檔案讀取紀錄，若不存在則建立預設資料"""
    if not os.path.exists(DATA_FILE):
        save_records(DEFAULT_RECORDS)
        return DEFAULT_RECORDS.copy()
    with open(DATA_FILE, "r", encoding="utf-8") as f:
        return json.load(f)


def save_records(records):
    """將紀錄儲存至 JSON 檔案"""
    with open(DATA_FILE, "w", encoding="utf-8") as f:
        json.dump(records, f, ensure_ascii=False, indent=2)


def print_table(records):
    """格式化輸出查詢結果"""
    if not records:
        print("\n[提示] 查無符合條件的出動紀錄。")
        return

    print(f"\n共找到 {len(records)} 筆紀錄：")
    print("-" * 85)
    print(f"{'案件編號':<14} {'出動時間':<17} {'分隊':<10} {'車號':<10} {'類型':<10} {'狀態':<8} {'地點'}")
    print("-" * 85)
    for r in records:
        print(
            f"{r['id']:<14} {r['datetime']:<17} {r['station']:<10} "
            f"{r['truck']:<10} {r['type']:<10} {r['status']:<8} {r['location']}"
        )
    print("-" * 85)


def search_records(records):
    """依關鍵字查詢紀錄"""
    keyword = input("請輸入查詢關鍵字（車號 / 分隊 / 地點 / 日期 / 案件類型）：").strip()
    if not keyword:
        print("[提示] 未輸入關鍵字。")
        return

    results = [
        r for r in records
        if keyword in r["id"]
        or keyword in r["datetime"]
        or keyword in r["station"]
        or keyword in r["truck"]
        or keyword in r["type"]
        or keyword in r["location"]
        or keyword in r["status"]
    ]
    print_table(results)


def add_record(records):
    """新增一筆消防車出動紀錄"""
    print("\n--- 新增出動紀錄 ---")
    station = input("出動分隊（例如：信義分隊）：").strip()
    truck = input("車輛編號（例如：雲梯車31）：").strip()
    incident_type = input("案件類型（例如：住宅火警 / 緊急救護 / 車禍救助）：").strip()
    location = input("發生地點：").strip()
    status = input("目前狀態（預設為「執勤中」，直接按 Enter 跳過）：").strip() or "執勤中"

    now_str = datetime.now().strftime("%Y-%m-%d %H:%M")
    date_code = datetime.now().strftime("%Y%m%d")
    new_id = f"F{date_code}-{len(records) + 1:02d}"

    new_item = {
        "id": new_id,
        "datetime": now_str,
        "station": station,
        "truck": truck,
        "type": incident_type,
        "location": location,
        "status": status,
    }
    records.append(new_item)
    save_records(records)
    print(f"\n[成功] 已新增紀錄（案件編號：{new_id}）並儲存！")


def update_status(records):
    """更新車輛返隊狀態"""
    target_id = input("請輸入要更新狀態的案件編號（例如 F20261120-03）：").strip()
    for r in records:
        if r["id"] == target_id:
            new_status = input(f"目前狀態為「{r['status']}」，請輸入新狀態（例如：已返隊）：").strip()
            if new_status:
                r["status"] = new_status
                save_records(records)
                print("[成功] 狀態已更新！")
            return
    print("[錯誤] 找不到該案件編號。")


def main():
    records = load_records()
    while True:
        print("\n==============================")
        print("   🚒 消防車出動紀錄查詢系統")
        print("==============================")
        print("1. 查詢出動紀錄（關鍵字搜尋）")
        print("2. 顯示所有出動紀錄")
        print("3. 新增一筆出動紀錄")
        print("4. 更新出動狀態（如：已返隊）")
        print("0. 離開系統")
        choice = input("請選擇功能 (0-4)：").strip()

        if choice == "1":
            search_records(records)
        elif choice == "2":
            print_table(records)
        elif choice == "3":
            add_record(records)
        elif choice == "4":
            update_status(records)
        elif choice == "0":
            print("系統已關閉。")
            break
        else:
            print("[錯誤] 請輸入 0 到 4 之間的數字。")


if __name__ == "__main__":
    main()
    print("TEST_START")