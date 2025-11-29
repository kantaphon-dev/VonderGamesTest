**ระบบที่ทำเสร็จ** ✅ -> เสร็จสมบูรณ์, ⚠️ -> ใช้งานได้แต่ยังติดบัคบางอย่าง
1. Time Hop System (3 hours) ✅
2. Inventory System (6 hours) ⚠️
3. Crafting System (4 hours) ✅
4. Combat System (5 hours) ⚠️

**การออกแบบระบบ**
- Time Hop System(1) ใช้ TimeManager ในการเปลี่ยน Text วันเวลา และกำหนด Function ในการเปลี่ยนเวลาด้วยการชนของตัว Player
- Inventory System(2) ใช้ ScriptableObject ในการเก็บข้อมูล Item ต่างๆว่า สามารถกดใช้ได้(Usable), รวมได้(Stackable) โดยมี InventoryManager ควบคุมความสามารถข้างต้น
- Crafting System(3) ใช้ Crafting Class เพื่อการเช็คว่า ของที่อยู่ใน Inventory เพียงพอต่อการคราฟ
- Combat System(4) ในส่วนของ Enemy MotherSlime และ BabySlime จะ Inherite มาจากคลาส Enemy มี HP, ChaseSpeed ไม่เท่ากัน และสามารถแตกตัวได้ปกติโดยการใช้ Function Die ใน MotherSlime

**ใช้งานได้แต่ยังติดบัคบางอย่าง ⚠️**
- Inventory System(2) สามารถย้ายของได้ตามช่องทั้ง Toolbar ไป MainInventory _ติดปัญหาตรงการกดใช้ StarItem จะไม่เลือกใช้ Stack ที่ต่ำที่สุดเวลากดใช้_
- Combat System(4) การโจมตีโดยที่ยังไม่มี Monster Spawn จะไม่มี AttackPenalty เมื่อมี Enemy ที่กำลังไล่ตามจะมี AttackPenalty ตามปกติ _บัคที่พบคือเมื่อออกจาก ChaseRange ของ Enemy แล้วกดโจมตี จะไม่มี AttackPenalty ซึ่งเกมไม่ควรจะเป็นแบบนั้น_

**แนวทางในการแก้ปัญหา**
- Inventory System(2) ต้องอาศัยความรู้และความเข้าใจเรื่อง Array Data มากกว่านี้ เป็นระบบที่ยากและยากมาตลอด เพราะต้องเชื่อมหลาย Class รวมถึงมีความสัมพันธ์กับคำสั่ง UI และ Array
- Combat System(4) หลังจากลองคิดทบทวบคิดว่าถ้าใช้ Unity Event (ไม่แน่ใจว่าจะเป็นวิธีที่ถูกต้องที่สุด) ในการเช็คว่า ถ้า Slime โดนโจมตีอยู่ถึงแม้ Player จะอยู่นอก ChaseRange ก็จะมี AttackPenalty ตามที่เกมควรจะเป็น (ตามความคิดของผู้เข้าร่วมการทดสอบ)

ปล. WASD - Move, M1 - Attack
