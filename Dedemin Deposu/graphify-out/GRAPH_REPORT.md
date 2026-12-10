# Graph Report - dd  (2026-12-10)

## Corpus Check
- 30 files · ~31,829 words
- Verdict: corpus is large enough that graph structure adds value.

## Summary
- 602 nodes · 1792 edges · 20 communities (11 shown, 9 thin omitted)
- Extraction: 97% EXTRACTED · 3% INFERRED · 0% AMBIGUOUS · INFERRED: 53 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Community Hubs (Navigation)
- DDUI
- DDLoc.T
- DDWash
- DDApp
- DDScreen
- DDApp.Start
- DDFinal
- DDAudio
- DDRules
- DDTutorial
- DDAds
- DDiOSPostBuild.cs
- DDPress
- DDTextureImporter
- DDCloudBuild.cs
- DDSafeArea

## God Nodes (most connected - your core abstractions)
1. `DDApp` - 76 edges
2. `DDWash` - 68 edges
3. `DDUI` - 37 edges
4. `DDAudio` - 36 edges
5. `DDScreen` - 28 edges
6. `DDHud` - 27 edges
7. `DDRules` - 26 edges
8. `DDWorkshopScreen` - 26 edges
9. `DDTutorial` - 23 edges
10. `DDShop` - 22 edges

## Surprising Connections (you probably didn't know these)
- `DDAlbum` --inherits--> `DDScreen`  [EXTRACTED]
  Assets/DedeminDeposu/Scripts/DDAlbum.cs → Assets/DedeminDeposu/Scripts/DDScreen.cs
- `DDApp` --references--> `DDAlbum`  [EXTRACTED]
  Assets/DedeminDeposu/Scripts/DDApp.cs → Assets/DedeminDeposu/Scripts/DDAlbum.cs
- `DDApp` --references--> `DDChapter`  [EXTRACTED]
  Assets/DedeminDeposu/Scripts/DDApp.cs → Assets/DedeminDeposu/Scripts/DDChapter.cs
- `DDApp` --references--> `DDComplete`  [EXTRACTED]
  Assets/DedeminDeposu/Scripts/DDApp.cs → Assets/DedeminDeposu/Scripts/DDComplete.cs
- `DDApp` --references--> `DDFinal`  [EXTRACTED]
  Assets/DedeminDeposu/Scripts/DDApp.cs → Assets/DedeminDeposu/Scripts/DDFinal.cs

## Import Cycles
- None detected.

## Communities (20 total, 9 thin omitted)

### Community 0 - "DDUI"
Cohesion: 0.10
Nodes (10): DDAlbum, DDUI, BodyFont, Circle, Gear, Gradient, Rounded, SoftCircle (+2 more)

### Community 1 - "DDLoc.T"
Cohesion: 0.07
Nodes (24): DDIAP, Available, Item, DDLoc, English, DDShop, AllowanceAmount, DDLayer (+16 more)

### Community 2 - "DDWash"
Cohesion: 0.07
Nodes (15): DDArt, DDAnalytics, DDWash, Active, CarpetNo, CarpetWorldRect, CurrentTool, DamagingSilk (+7 more)

### Community 3 - "DDApp"
Cohesion: 0.06
Nodes (17): DDApp, Album, ChapterScreen, Complete, Final, Hud, I, Intro (+9 more)

### Community 4 - "DDScreen"
Cohesion: 0.07
Nodes (18): DDHud, Chip, CoinTarget, ShopButton, Slot, Wash, WorkshopButton, DDMenu (+10 more)

### Community 5 - "DDApp.Start"
Cohesion: 0.08
Nodes (12): DDCloud, PlayerId, SignedIn, DDSave, Snapshot, DDWorkshop, Active, DryCount (+4 more)

### Community 6 - "DDFinal"
Cohesion: 0.10
Nodes (4): DDChapter, DDComplete, DDFinal, Step

### Community 7 - "DDAudio"
Cohesion: 0.12
Nodes (3): DDAudio, DDIntro, Step

### Community 8 - "DDRules"
Cohesion: 0.10
Nodes (16): DDRules, ApprenticeValue, ApprenticeWashTime, BrushMult, BrushRadiusPx, CarpetNo, CarpetSpec, Chapter (+8 more)

### Community 9 - "DDTutorial"
Cohesion: 0.11
Nodes (14): DDMood, Normal, Proud, Smile, Think, DDMoods, DDTutorial, FingerMode (+6 more)

### Community 10 - "DDAds"
Cohesion: 0.13
Nodes (8): DDAds, Busy, InterstitialId, PrivacyOptionsRequired, RemoveAds, RewardedId, RewardedReady, UseTestAds

## Knowledge Gaps
- **86 isolated node(s):** `UseTestAds`, `RewardedId`, `InterstitialId`, `Busy`, `RemoveAds` (+81 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 143 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **9 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `DDApp` connect `DDApp` to `DDUI`, `DDLoc.T`, `DDWash`, `DDScreen`, `DDApp.Start`, `DDFinal`, `DDAudio`, `DDRules`, `DDTutorial`, `DDUI.cs`?**
  _High betweenness centrality (0.202) - this node is a cross-community bridge._
- **What connects `UseTestAds`, `RewardedId`, `InterstitialId` to the rest of the system?**
  _86 weakly-connected nodes found - possible missing edges._
- **Should `DDUI` be split into smaller, more focused modules?**
  _Cohesion score 0.10478771454381211 - nodes in this community are weakly interconnected._
- **Why does `DDWash` connect `DDWash` to `DDLoc.T`, `DDApp`, `DDScreen`, `DDApp.Start`, `DDFinal`, `DDAudio`, `DDRules`, `DDTutorial`, `DDUI.cs`, `DDSafeArea`?**
  _High betweenness centrality (0.199) - this node is a cross-community bridge._
- **Should `DDLoc.T` be split into smaller, more focused modules?**
  _Cohesion score 0.06542443064182195 - nodes in this community are weakly interconnected._
- **Why does `DDAudio` connect `DDAudio` to `DDLoc.T`, `DDWash`, `DDApp`, `DDScreen`, `DDApp.Start`, `DDFinal`, `DDAds`, `system_collections_generic`?**
  _High betweenness centrality (0.066) - this node is a cross-community bridge._
- **Should `DDWash` be split into smaller, more focused modules?**
  _Cohesion score 0.06557377049180328 - nodes in this community are weakly interconnected._