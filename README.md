# Mystic Woods: Infused Arcana

A top-down roguelike dungeon crawler made in Unity, with procedurally generated floors and items that change your stats.

![Mystic Woods: Infused Arcana](https://raw.githubusercontent.com/Saridpon/Portfolio/1481e8babacc034d2b313ac39431c89f09a5a3c1/image/Mystics%20wood.png)

เกม Roguelike Dungeon Crawler มุมมองจากด้านบน เดินสำรวจดันเจี้ยนที่สุ่มใหม่ทุกครั้ง เก็บไอเทม และเอาชนะบอส

## Controls

| ปุ่ม | การทำงาน |
| --- | --- |
| `W` `A` `S` `D` | เดิน |
| ปุ่มลูกศร | ยิง 4 ทิศ กดค้างเพื่อยิงต่อเนื่อง |
| `Space` | สร้างกำแพงไฟ เมื่อมีไอเทม Hellfire Seal |
| `Esc` | หยุดเกมและเปิดเมนู |

## Features

- **Procedural Dungeon** สุ่มแผนที่จาก Seed มีห้องหลายรูปทรง ห้องไอเทม และร้านค้า ห้องบอสอยู่ที่ทางตันไกลที่สุดจากห้องเริ่มเสมอ
- **Stat และ Item** เก็บข้อมูลใน ScriptableObject และคำนวณค่าใหม่จากค่าพื้นฐานทุกครั้งที่ไอเทมเปลี่ยน
- **ศัตรูและบอส** เช่น Spear Frog ที่เล็งดักทางผู้เล่น และบอส Thornveil ที่ยิงหนักขึ้นเมื่อเลือดเหลือครึ่ง
- **สมุดบันทึก** รวมมอนสเตอร์และไอเทมที่เคยเจอ

## Project structure

โค้ดของเกมอยู่ใน `Assets/Script`

| โฟลเดอร์ | หน้าที่ |
| --- | --- |
| `Player` | การเดิน การยิง เลือด ค่าพลัง และ Inventory |
| `Room Generation` | สุ่มแผนที่และสร้างห้องกับทางเดิน |
| `Room` | ประตู การเปลี่ยนห้อง และสถานะของห้อง |
| `enemy Ai` | ศัตรูและบอส |
| `item`, `Economy` | ไอเทม ราคา และเหรียญ |
| `bullets` | กระสุนและกำแพงไฟ |
| `UI`, `Sound`, `Background` | หน้าจอ เสียง และฉากหลัง |

`Assets/Editor/DungeonCheck.cs` ทดสอบแผนที่ 500 Seed จากเมนู **Tools > Dungeon > Check 500 Seeds** ว่าทุกห้องเดินถึงและไม่ซ้อนกัน

## Note

Repository นี้มีเฉพาะโค้ด C# ไม่มี Scene, Prefab และภาพ จึงเปิดเล่นใน Unity โดยตรงไม่ได้
