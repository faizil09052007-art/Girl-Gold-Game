using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace CityAdventure.Editor
{
    public static class CityFactory
    {
        public static GameObject BuildCity(Dictionary<string, Material> mats, out Transform playerSpawn, out Transform enemySpawn, out List<Coin> spawnedCoins)
        {
            GameObject cityRoot = new GameObject("City_Environment");

            spawnedCoins = new List<Coin>();

            // 1. Base Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground_Base";
            ground.transform.SetParent(cityRoot.transform, false);
            ground.transform.position = new Vector3(0f, -0.05f, 0f);
            ground.transform.localScale = new Vector3(18f, 1f, 18f); // 180m x 180m
            ground.GetComponent<Renderer>().sharedMaterial = mats["Mat_Grass"];
            SetStatic(ground);

            // 2. Roads Grid
            GameObject roadsContainer = new GameObject("Roads");
            roadsContainer.transform.SetParent(cityRoot.transform, false);

            float[] roadXs = new float[] { -42f, 0f, 42f };
            float[] roadZs = new float[] { -42f, 0f, 42f };
            float roadWidth = 9.0f;
            float citySize = 150f;

            // North-South Avenues
            for (int i = 0; i < roadXs.Length; i++)
            {
                CreateRoadSegment(roadsContainer.transform, new Vector3(roadXs[i], 0f, 0f), new Vector3(roadWidth, 0.05f, citySize), mats["Mat_Road"], mats["Mat_RoadMarkingYellow"], mats["Mat_RoadMarkingWhite"], true);
            }

            // East-West Streets
            for (int i = 0; i < roadZs.Length; i++)
            {
                CreateRoadSegment(roadsContainer.transform, new Vector3(0f, 0f, roadZs[i]), new Vector3(citySize, 0.05f, roadWidth), mats["Mat_Road"], mats["Mat_RoadMarkingYellow"], mats["Mat_RoadMarkingWhite"], false);
            }

            // 3. Sidewalks along roads
            GameObject sidewalksContainer = new GameObject("Sidewalks");
            sidewalksContainer.transform.SetParent(cityRoot.transform, false);

            float swWidth = 2.4f;
            float swHeight = 0.22f;

            // Sidewalk blocks
            BuildSidewalkGrid(sidewalksContainer.transform, roadXs, roadZs, roadWidth, swWidth, swHeight, mats["Mat_Sidewalk"]);

            // 4. Central Park & Plaza (Center block: between X -36 to 36, Z -36 to 36, excluding roads)
            // Note: Roads are at -42, 0, 42. So quadrant between 0 and 42 has park or buildings.
            // Let's place the Central Park in the South-East quadrant (X: 6 to 36, Z: -36 to -6)
            GameObject parkContainer = new GameObject("Central_Park");
            parkContainer.transform.SetParent(cityRoot.transform, false);
            parkContainer.transform.position = new Vector3(21f, 0f, -21f);

            BuildCentralPark(parkContainer.transform, mats);

            // 5. Buildings
            GameObject buildingsContainer = new GameObject("Buildings");
            buildingsContainer.transform.SetParent(cityRoot.transform, false);

            // Commercial district: North-East block (X: 6 to 36, Z: 6 to 36)
            BuildCommercialDistrict(buildingsContainer.transform, new Vector3(21f, 0f, 21f), mats);

            // Residential district: South-West block (X: -36 to -6, Z: -36 to -6)
            BuildResidentialDistrict(buildingsContainer.transform, new Vector3(-21f, 0f, -21f), mats);

            // Office tower / Modern high-rise district: North-West block (X: -36 to -6, Z: 6 to 36)
            BuildOfficeDistrict(buildingsContainer.transform, new Vector3(-21f, 0f, 21f), mats);

            // Outer perimeter buildings and scenic skyline
            BuildPerimeterCity(buildingsContainer.transform, mats);

            // 6. Street Furniture & Props (Streetlights, benches, bus stops, barriers)
            GameObject propsContainer = new GameObject("Street_Props");
            propsContainer.transform.SetParent(cityRoot.transform, false);
            BuildStreetProps(propsContainer.transform, roadXs, roadZs, roadWidth, mats);

            // 7. Dangerous Obstacles (Hazard barricades, electric traps, steam vents)
            GameObject obstaclesContainer = new GameObject("Obstacles");
            obstaclesContainer.transform.SetParent(cityRoot.transform, false);
            BuildObstacles(obstaclesContainer.transform, mats);

            // 8. Collectible Gold Coins (35+ distributed throughout city)
            GameObject coinsContainer = new GameObject("Collectible_Coins");
            coinsContainer.transform.SetParent(cityRoot.transform, false);
            BuildCoins(coinsContainer.transform, mats["Mat_GoldCoin"], spawnedCoins);

            // 9. Spawn Points
            GameObject pSpawnObj = new GameObject("PlayerSpawnPoint");
            pSpawnObj.transform.SetParent(cityRoot.transform, false);
            pSpawnObj.transform.position = new Vector3(6f, 0.25f, -6f); // Sidewalk edge near park entrance
            pSpawnObj.transform.rotation = Quaternion.Euler(0f, 45f, 0f);
            playerSpawn = pSpawnObj.transform;

            GameObject eSpawnObj = new GameObject("EnemySpawnPoint");
            eSpawnObj.transform.SetParent(cityRoot.transform, false);
            eSpawnObj.transform.position = new Vector3(-35f, 0.25f, 35f); // Deep in North-West alley
            eSpawnObj.transform.rotation = Quaternion.Euler(0f, 135f, 0f);
            enemySpawn = eSpawnObj.transform;

            return cityRoot;
        }

        private static void CreateRoadSegment(Transform parent, Vector3 pos, Vector3 size, Material matRoad, Material matYellow, Material matWhite, bool isNorthSouth)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = isNorthSouth ? "Road_Avenue_NS" : "Road_Street_EW";
            road.transform.SetParent(parent, false);
            road.transform.position = pos;
            road.transform.localScale = size;
            road.GetComponent<Renderer>().sharedMaterial = matRoad;
            SetStatic(road);

            // Yellow Center Line
            GameObject yellowLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            yellowLine.name = "Marking_CenterYellow";
            yellowLine.transform.SetParent(road.transform, false);
            yellowLine.transform.localPosition = new Vector3(0f, 0.51f, 0f);
            yellowLine.transform.localScale = isNorthSouth ? new Vector3(0.04f, 0.05f, 1f) : new Vector3(1f, 0.05f, 0.04f);
            Object.DestroyImmediate(yellowLine.GetComponent<Collider>());
            yellowLine.GetComponent<Renderer>().sharedMaterial = matYellow;
            SetStatic(yellowLine);

            // White Edge Markings
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject whiteLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
                whiteLine.name = "Marking_EdgeWhite";
                whiteLine.transform.SetParent(road.transform, false);
                whiteLine.transform.localPosition = isNorthSouth ? new Vector3(s * 0.44f, 0.51f, 0f) : new Vector3(0f, 0.51f, s * 0.44f);
                whiteLine.transform.localScale = isNorthSouth ? new Vector3(0.025f, 0.05f, 1f) : new Vector3(1f, 0.05f, 0.025f);
                Object.DestroyImmediate(whiteLine.GetComponent<Collider>());
                whiteLine.GetComponent<Renderer>().sharedMaterial = matWhite;
                SetStatic(whiteLine);
            }
        }

        private static void BuildSidewalkGrid(Transform parent, float[] roadXs, float[] roadZs, float roadW, float swW, float swH, Material matSw)
        {
            // Create sidewalk strips along both sides of each road
            for (int i = 0; i < roadXs.Length; i++)
            {
                float rx = roadXs[i];
                float halfRoad = roadW * 0.5f;
                float halfSw = swW * 0.5f;

                // Left sidewalk strip
                CreateSidewalkStrip(parent, new Vector3(rx - halfRoad - halfSw, swH * 0.5f, 0f), new Vector3(swW, swH, 150f), matSw);
                // Right sidewalk strip
                CreateSidewalkStrip(parent, new Vector3(rx + halfRoad + halfSw, swH * 0.5f, 0f), new Vector3(swW, swH, 150f), matSw);
            }

            for (int j = 0; j < roadZs.Length; j++)
            {
                float rz = roadZs[j];
                float halfRoad = roadW * 0.5f;
                float halfSw = swW * 0.5f;

                // Bottom sidewalk strip
                CreateSidewalkStrip(parent, new Vector3(0f, swH * 0.5f, rz - halfRoad - halfSw), new Vector3(150f, swH, swW), matSw);
                // Top sidewalk strip
                CreateSidewalkStrip(parent, new Vector3(0f, swH * 0.5f, rz + halfRoad + halfSw), new Vector3(150f, swH, swW), matSw);
            }
        }

        private static void CreateSidewalkStrip(Transform parent, Vector3 pos, Vector3 size, Material mat)
        {
            GameObject sw = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sw.name = "Sidewalk";
            sw.transform.SetParent(parent, false);
            sw.transform.position = pos;
            sw.transform.localScale = size;
            sw.GetComponent<Renderer>().sharedMaterial = mat;
            SetStatic(sw);
        }

        private static void BuildCentralPark(Transform parent, Dictionary<string, Material> mats)
        {
            // Grass base for park block (approx 30m x 30m)
            GameObject lawn = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lawn.name = "Park_Lawn";
            lawn.transform.SetParent(parent, false);
            lawn.transform.position = new Vector3(0f, 0.12f, 0f);
            lawn.transform.localScale = new Vector3(29f, 0.25f, 29f);
            lawn.GetComponent<Renderer>().sharedMaterial = mats["Mat_Grass"];
            SetStatic(lawn);

            // Cross stone pathways (width 3m)
            GameObject pathNS = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pathNS.name = "Park_Path_NS";
            pathNS.transform.SetParent(parent, false);
            pathNS.transform.position = new Vector3(0f, 0.26f, 0f);
            pathNS.transform.localScale = new Vector3(3.2f, 0.05f, 29f);
            pathNS.GetComponent<Renderer>().sharedMaterial = mats["Mat_Sidewalk"];
            SetStatic(pathNS);

            GameObject pathEW = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pathEW.name = "Park_Path_EW";
            pathEW.transform.SetParent(parent, false);
            pathEW.transform.position = new Vector3(0f, 0.26f, 0f);
            pathEW.transform.localScale = new Vector3(29f, 0.05f, 3.2f);
            pathEW.GetComponent<Renderer>().sharedMaterial = mats["Mat_Sidewalk"];
            SetStatic(pathEW);

            // Central Fountain
            BuildFountain(parent, new Vector3(0f, 0.28f, 0f), mats);

            // Park Benches (6 benches)
            Vector3[] benchPositions = new Vector3[]
            {
                new Vector3(-4.5f, 0.28f, 3f),
                new Vector3(-4.5f, 0.28f, -3f),
                new Vector3(4.5f, 0.28f, 3f),
                new Vector3(4.5f, 0.28f, -3f),
                new Vector3(3f, 0.28f, 4.5f),
                new Vector3(-3f, 0.28f, 4.5f)
            };
            float[] benchYaws = new float[] { 90f, 90f, -90f, -90f, 180f, 180f };

            for (int i = 0; i < benchPositions.Length; i++)
            {
                BuildBench(parent, benchPositions[i], Quaternion.Euler(0f, benchYaws[i], 0f), mats);
            }

            // Stylized Trees (8 trees around park quadrants)
            Vector3[] treePositions = new Vector3[]
            {
                new Vector3(-8f, 0.28f, 8f),
                new Vector3(-12f, 0.28f, 4f),
                new Vector3(-8f, 0.28f, -8f),
                new Vector3(-12f, 0.28f, -4f),
                new Vector3(8f, 0.28f, 8f),
                new Vector3(12f, 0.28f, 4f),
                new Vector3(8f, 0.28f, -8f),
                new Vector3(12f, 0.28f, -4f)
            };

            for (int i = 0; i < treePositions.Length; i++)
            {
                BuildStylizedTree(parent, treePositions[i], mats);
            }

            // Flower bushes (12 colorful bushes)
            Vector3[] flowerPositions = new Vector3[]
            {
                new Vector3(-5f, 0.28f, 7f), new Vector3(-7f, 0.28f, 5f),
                new Vector3(5f, 0.28f, 7f), new Vector3(7f, 0.28f, 5f),
                new Vector3(-5f, 0.28f, -7f), new Vector3(-7f, 0.28f, -5f),
                new Vector3(5f, 0.28f, -7f), new Vector3(7f, 0.28f, -5f),
                new Vector3(-2.5f, 0.28f, 8f), new Vector3(2.5f, 0.28f, 8f),
                new Vector3(-2.5f, 0.28f, -8f), new Vector3(2.5f, 0.28f, -8f)
            };

            string[] flowerMatKeys = new string[] { "Mat_FlowerRed", "Mat_FlowerYellow", "Mat_FlowerPurple" };
            for (int i = 0; i < flowerPositions.Length; i++)
            {
                Material flMat = mats[flowerMatKeys[i % 3]];
                BuildFlowerBush(parent, flowerPositions[i], mats["Mat_TreeFoliage"], flMat);
            }

            // Park lanterns
            Vector3[] lanternPositions = new Vector3[]
            {
                new Vector3(-2.2f, 0.28f, -2.2f),
                new Vector3(2.2f, 0.28f, -2.2f),
                new Vector3(-2.2f, 0.28f, 2.2f),
                new Vector3(2.2f, 0.28f, 2.2f)
            };
            for (int i = 0; i < lanternPositions.Length; i++)
            {
                BuildParkLantern(parent, lanternPositions[i], mats);
            }
        }

        private static void BuildFountain(Transform parent, Vector3 localPos, Dictionary<string, Material> mats)
        {
            GameObject fountain = new GameObject("Central_Fountain");
            fountain.transform.SetParent(parent, false);
            fountain.transform.localPosition = localPos;

            // Outer Basin (cylinder)
            GameObject basinOuter = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            basinOuter.name = "Basin_Outer";
            basinOuter.transform.SetParent(fountain.transform, false);
            basinOuter.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            basinOuter.transform.localScale = new Vector3(5.5f, 0.35f, 5.5f);
            basinOuter.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
            SetStatic(basinOuter);

            // Water Plane
            GameObject water = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            water.name = "Water_Surface";
            water.transform.SetParent(fountain.transform, false);
            water.transform.localPosition = new Vector3(0f, 0.65f, 0f);
            water.transform.localScale = new Vector3(5.1f, 0.05f, 5.1f);
            Object.DestroyImmediate(water.GetComponent<Collider>());
            water.GetComponent<Renderer>().sharedMaterial = mats["Mat_FountainWater"];
            SetStatic(water);

            // Center Column & Upper Tier
            GameObject col = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            col.name = "Column_Pillar";
            col.transform.SetParent(fountain.transform, false);
            col.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            col.transform.localScale = new Vector3(1.1f, 0.8f, 1.1f);
            col.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
            SetStatic(col);

            GameObject upperBowl = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            upperBowl.name = "Upper_Bowl";
            upperBowl.transform.SetParent(fountain.transform, false);
            upperBowl.transform.localPosition = new Vector3(0f, 1.75f, 0f);
            upperBowl.transform.localScale = new Vector3(2.5f, 0.22f, 2.5f);
            upperBowl.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
            SetStatic(upperBowl);
        }

        private static void BuildBench(Transform parent, Vector3 pos, Quaternion rot, Dictionary<string, Material> mats)
        {
            GameObject bench = new GameObject("Park_Bench");
            bench.transform.SetParent(parent, false);
            bench.transform.localPosition = pos;
            bench.transform.localRotation = rot;

            // Wooden Seat
            GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seat.name = "Seat_Plank";
            seat.transform.SetParent(bench.transform, false);
            seat.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            seat.transform.localScale = new Vector3(1.8f, 0.08f, 0.5f);
            seat.GetComponent<Renderer>().sharedMaterial = mats["Mat_BenchWood"];
            SetStatic(seat);

            // Wooden Backrest
            GameObject back = GameObject.CreatePrimitive(PrimitiveType.Cube);
            back.name = "Backrest_Plank";
            back.transform.SetParent(bench.transform, false);
            back.transform.localPosition = new Vector3(0f, 0.8f, -0.22f);
            back.transform.localScale = new Vector3(1.8f, 0.35f, 0.08f);
            back.GetComponent<Renderer>().sharedMaterial = mats["Mat_BenchWood"];
            SetStatic(back);

            // Metal legs
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.name = "Metal_Leg";
                leg.transform.SetParent(bench.transform, false);
                leg.transform.localPosition = new Vector3(s * 0.75f, 0.22f, 0f);
                leg.transform.localScale = new Vector3(0.08f, 0.44f, 0.45f);
                leg.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
                SetStatic(leg);
            }
        }

        public static void BuildStylizedTree(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject tree = new GameObject("Stylized_Tree");
            tree.transform.SetParent(parent, false);
            tree.transform.localPosition = pos;

            // Trunk
            GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            trunk.transform.localScale = new Vector3(0.55f, 1.6f, 0.55f);
            trunk.GetComponent<Renderer>().sharedMaterial = mats["Mat_TreeBark"];
            SetStatic(trunk);

            // Foliage Tier 1 (Lower large sphere)
            GameObject f1 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            f1.name = "Foliage_Tier1";
            f1.transform.SetParent(tree.transform, false);
            f1.transform.localPosition = new Vector3(0f, 3.6f, 0f);
            f1.transform.localScale = new Vector3(3.4f, 2.2f, 3.4f);
            f1.GetComponent<Renderer>().sharedMaterial = mats["Mat_TreeFoliage"];
            SetStatic(f1);

            // Foliage Tier 2 (Upper smaller sphere)
            GameObject f2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            f2.name = "Foliage_Tier2";
            f2.transform.SetParent(tree.transform, false);
            f2.transform.localPosition = new Vector3(0f, 4.8f, 0f);
            f2.transform.localScale = new Vector3(2.4f, 1.8f, 2.4f);
            f2.GetComponent<Renderer>().sharedMaterial = mats["Mat_TreeFoliage"];
            SetStatic(f2);
        }

        private static void BuildFlowerBush(Transform parent, Vector3 pos, Material matFoliage, Material matFlower)
        {
            GameObject bush = new GameObject("Flower_Bush");
            bush.transform.SetParent(parent, false);
            bush.transform.localPosition = pos;

            // Green bush base
            GameObject foliage = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            foliage.name = "Bush_Foliage";
            foliage.transform.SetParent(bush.transform, false);
            foliage.transform.localPosition = new Vector3(0f, 0.45f, 0f);
            foliage.transform.localScale = new Vector3(1.3f, 0.9f, 1.3f);
            foliage.GetComponent<Renderer>().sharedMaterial = matFoliage;
            SetStatic(foliage);

            // Flower blossoms
            Vector3[] blossoms = new Vector3[]
            {
                new Vector3(0.3f, 0.8f, 0.2f),
                new Vector3(-0.3f, 0.75f, 0.25f),
                new Vector3(0.1f, 0.82f, -0.3f),
                new Vector3(-0.25f, 0.78f, -0.2f)
            };

            for (int i = 0; i < blossoms.Length; i++)
            {
                GameObject flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                flower.name = "Blossom";
                flower.transform.SetParent(bush.transform, false);
                flower.transform.localPosition = blossoms[i];
                flower.transform.localScale = new Vector3(0.22f, 0.22f, 0.22f);
                Object.DestroyImmediate(flower.GetComponent<Collider>());
                flower.GetComponent<Renderer>().sharedMaterial = matFlower;
                SetStatic(flower);
            }
        }

        private static void BuildParkLantern(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject lantern = new GameObject("Park_Lantern");
            lantern.transform.SetParent(parent, false);
            lantern.transform.localPosition = pos;

            // Post
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "Lantern_Post";
            post.transform.SetParent(lantern.transform, false);
            post.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            post.transform.localScale = new Vector3(0.15f, 1.4f, 0.15f);
            post.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
            SetStatic(post);

            // Lamp head
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lamp.name = "Lantern_Head";
            lamp.transform.SetParent(lantern.transform, false);
            lamp.transform.localPosition = new Vector3(0f, 2.85f, 0f);
            lamp.transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
            lamp.GetComponent<Renderer>().sharedMaterial = mats["Mat_EmissiveLight"];
            SetStatic(lamp);

            // Warm Light
            Light light = lamp.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.92f, 0.75f);
            light.intensity = 1.6f;
            light.range = 8.0f;
            light.shadows = LightShadows.None;
        }

        private static void BuildCommercialDistrict(Transform parent, Vector3 center, Dictionary<string, Material> mats)
        {
            // 4 Commercial store buildings (Bakery, Cafe, Tech Store, Fashion Boutique)
            Vector3[] shopOffsets = new Vector3[]
            {
                new Vector3(-6.5f, 0f, -6.5f),
                new Vector3(6.5f, 0f, -6.5f),
                new Vector3(-6.5f, 0f, 6.5f),
                new Vector3(6.5f, 0f, 6.5f)
            };

            string[] names = new string[] { "Store_Cafe", "Store_Bakery", "Store_Tech", "Store_Boutique" };
            Material[] awnings = new Material[] { mats["Mat_AwningRed"], mats["Mat_AwningBlue"], mats["Mat_AwningRed"], mats["Mat_AwningBlue"] };

            for (int i = 0; i < shopOffsets.Length; i++)
            {
                BuildCommercialShop(parent, center + shopOffsets[i], names[i], awnings[i], mats);
            }
        }

        private static void BuildCommercialShop(Transform parent, Vector3 pos, string name, Material matAwning, Dictionary<string, Material> mats)
        {
            GameObject shop = new GameObject(name);
            shop.transform.SetParent(parent, false);
            shop.transform.position = pos;

            // Main 2-story building body
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Building_Body";
            body.transform.SetParent(shop.transform, false);
            body.transform.localPosition = new Vector3(0f, 4.5f, 0f);
            body.transform.localScale = new Vector3(10.5f, 9.0f, 10.5f);
            body.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
            SetStatic(body);

            // Front Storefront Glass Display
            GameObject glass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            glass.name = "Glass_Display";
            glass.transform.SetParent(shop.transform, false);
            glass.transform.localPosition = new Vector3(0f, 2.0f, 5.3f);
            glass.transform.localScale = new Vector3(8.0f, 3.2f, 0.2f);
            glass.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingGlass"];
            SetStatic(glass);

            // Striped Awning over storefront
            GameObject awning = GameObject.CreatePrimitive(PrimitiveType.Cube);
            awning.name = "Store_Awning";
            awning.transform.SetParent(shop.transform, false);
            awning.transform.localPosition = new Vector3(0f, 3.8f, 5.8f);
            awning.transform.localRotation = Quaternion.Euler(22f, 0f, 0f);
            awning.transform.localScale = new Vector3(8.4f, 0.15f, 1.8f);
            awning.GetComponent<Renderer>().sharedMaterial = matAwning;
            SetStatic(awning);

            // Roof parapet
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof_Parapet";
            roof.transform.SetParent(shop.transform, false);
            roof.transform.localPosition = new Vector3(0f, 9.2f, 0f);
            roof.transform.localScale = new Vector3(10.8f, 0.4f, 10.8f);
            roof.GetComponent<Renderer>().sharedMaterial = mats["Mat_Roof"];
            SetStatic(roof);
        }

        private static void BuildResidentialDistrict(Transform parent, Vector3 center, Dictionary<string, Material> mats)
        {
            // 4 modern residential townhomes/houses with pitched roofs
            Vector3[] houseOffsets = new Vector3[]
            {
                new Vector3(-7f, 0f, -7f),
                new Vector3(7f, 0f, -7f),
                new Vector3(-7f, 0f, 7f),
                new Vector3(7f, 0f, 7f)
            };

            for (int i = 0; i < houseOffsets.Length; i++)
            {
                BuildTownhouse(parent, center + houseOffsets[i], $"Townhouse_{i + 1}", mats);
            }
        }

        private static void BuildTownhouse(Transform parent, Vector3 pos, string name, Dictionary<string, Material> mats)
        {
            GameObject house = new GameObject(name);
            house.transform.SetParent(parent, false);
            house.transform.position = pos;

            // Main Brick Body
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "House_Body";
            body.transform.SetParent(house.transform, false);
            body.transform.localPosition = new Vector3(0f, 3.5f, 0f);
            body.transform.localScale = new Vector3(9.5f, 7.0f, 9.5f);
            body.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingBrick"];
            SetStatic(body);

            // Pitched Roof (triangular prism simulation using rotated cubes)
            GameObject roofLeft = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roofLeft.name = "Roof_SlopeA";
            roofLeft.transform.SetParent(house.transform, false);
            roofLeft.transform.localPosition = new Vector3(-2.6f, 8.2f, 0f);
            roofLeft.transform.localRotation = Quaternion.Euler(0f, 0f, 30f);
            roofLeft.transform.localScale = new Vector3(6.5f, 0.35f, 10.2f);
            roofLeft.GetComponent<Renderer>().sharedMaterial = mats["Mat_Roof"];
            SetStatic(roofLeft);

            GameObject roofRight = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roofRight.name = "Roof_SlopeB";
            roofRight.transform.SetParent(house.transform, false);
            roofRight.transform.localPosition = new Vector3(2.6f, 8.2f, 0f);
            roofRight.transform.localRotation = Quaternion.Euler(0f, 0f, -30f);
            roofRight.transform.localScale = new Vector3(6.5f, 0.35f, 10.2f);
            roofRight.GetComponent<Renderer>().sharedMaterial = mats["Mat_Roof"];
            SetStatic(roofRight);

            // Front door & windows
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Front_Door";
            door.transform.SetParent(house.transform, false);
            door.transform.localPosition = new Vector3(0f, 1.2f, 4.8f);
            door.transform.localScale = new Vector3(1.4f, 2.4f, 0.15f);
            door.GetComponent<Renderer>().sharedMaterial = mats["Mat_BenchWood"];
            SetStatic(door);

            // Upper Windows
            for (int s = -1; s <= 1; s += 2)
            {
                GameObject win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = "Window";
                win.transform.SetParent(house.transform, false);
                win.transform.localPosition = new Vector3(s * 2.6f, 4.8f, 4.8f);
                win.transform.localScale = new Vector3(1.8f, 1.6f, 0.15f);
                win.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingGlass"];
                SetStatic(win);
            }
        }

        private static void BuildOfficeDistrict(Transform parent, Vector3 center, Dictionary<string, Material> mats)
        {
            // 4 sleek office towers with varied heights (18m to 30m)
            Vector3[] towerOffsets = new Vector3[]
            {
                new Vector3(-7f, 0f, -7f),
                new Vector3(7f, 0f, -7f),
                new Vector3(-7f, 0f, 7f),
                new Vector3(7f, 0f, 7f)
            };

            float[] heights = new float[] { 22f, 30f, 26f, 18f };

            for (int i = 0; i < towerOffsets.Length; i++)
            {
                BuildOfficeTower(parent, center + towerOffsets[i], $"Office_Tower_{i + 1}", heights[i], mats);
            }
        }

        private static void BuildOfficeTower(Transform parent, Vector3 pos, string name, float height, Dictionary<string, Material> mats)
        {
            GameObject tower = new GameObject(name);
            tower.transform.SetParent(parent, false);
            tower.transform.position = pos;

            // Main Tower Body (Glass facade)
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "Tower_Body";
            body.transform.SetParent(tower.transform, false);
            body.transform.localPosition = new Vector3(0f, height * 0.5f, 0f);
            body.transform.localScale = new Vector3(11f, height, 11f);
            body.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingGlass"];
            SetStatic(body);

            // Structural Corner Pillars
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    GameObject pillar = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pillar.name = "Structural_Pillar";
                    pillar.transform.SetParent(tower.transform, false);
                    pillar.transform.localPosition = new Vector3(x * 5.55f, height * 0.5f, z * 5.55f);
                    pillar.transform.localScale = new Vector3(0.6f, height + 0.5f, 0.6f);
                    pillar.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
                    SetStatic(pillar);
                }
            }

            // Rooftop AC chiller units
            GameObject acUnit = GameObject.CreatePrimitive(PrimitiveType.Cube);
            acUnit.name = "Rooftop_AC";
            acUnit.transform.SetParent(tower.transform, false);
            acUnit.transform.localPosition = new Vector3(0f, height + 0.8f, 0f);
            acUnit.transform.localScale = new Vector3(4.5f, 1.6f, 4.5f);
            acUnit.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
            SetStatic(acUnit);
        }

        private static void BuildPerimeterCity(Transform parent, Dictionary<string, Material> mats)
        {
            // Perimeter background buildings along edges of city (X = +/- 65m, Z = +/- 65m)
            for (int i = -3; i <= 3; i++)
            {
                float offset = i * 18f;

                // North wall buildings
                BuildSkylineBlock(parent, new Vector3(offset, 0f, 65f), mats);
                // South wall buildings
                BuildSkylineBlock(parent, new Vector3(offset, 0f, -65f), mats);
                // East wall buildings
                BuildSkylineBlock(parent, new Vector3(65f, 0f, offset), mats);
                // West wall buildings
                BuildSkylineBlock(parent, new Vector3(-65f, 0f, offset), mats);
            }
        }

        private static void BuildSkylineBlock(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject bld = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bld.name = "Perimeter_Building";
            bld.transform.SetParent(parent, false);
            float h = Random.Range(16f, 28f);
            bld.transform.position = pos + new Vector3(0f, h * 0.5f, 0f);
            bld.transform.localScale = new Vector3(15f, h, 15f);
            bld.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingConcrete"];
            SetStatic(bld);
        }

        private static void BuildStreetProps(Transform parent, float[] roadXs, float[] roadZs, float roadW, Dictionary<string, Material> mats)
        {
            float halfRoad = roadW * 0.5f;

            // Streetlights along roads
            for (int i = 0; i < roadXs.Length; i++)
            {
                float rx = roadXs[i];
                for (int z = -45; z <= 45; z += 30)
                {
                    BuildModernStreetlight(parent, new Vector3(rx - halfRoad - 1.2f, 0.22f, z), 90f, mats);
                    BuildModernStreetlight(parent, new Vector3(rx + halfRoad + 1.2f, 0.22f, z), -90f, mats);
                }
            }

            // Bus stop shelters (2 shelters on main avenue)
            BuildBusStop(parent, new Vector3(-6f, 0.22f, -15f), 90f, mats);
            BuildBusStop(parent, new Vector3(6f, 0.22f, 15f), -90f, mats);
        }

        private static void BuildModernStreetlight(Transform parent, Vector3 pos, float yaw, Dictionary<string, Material> mats)
        {
            GameObject lamp = new GameObject("Streetlight");
            lamp.transform.SetParent(parent, false);
            lamp.transform.position = pos;
            lamp.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Tall Curved Pole
            GameObject pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Pole";
            pole.transform.SetParent(lamp.transform, false);
            pole.transform.localPosition = new Vector3(0f, 2.5f, 0f);
            pole.transform.localScale = new Vector3(0.18f, 2.5f, 0.18f);
            pole.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
            SetStatic(pole);

            // Overhead Arm extending over road
            GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Cube);
            arm.name = "Arm";
            arm.transform.SetParent(lamp.transform, false);
            arm.transform.localPosition = new Vector3(0.8f, 5.0f, 0f);
            arm.transform.localScale = new Vector3(1.8f, 0.12f, 0.18f);
            arm.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
            SetStatic(arm);

            // Emissive Luminaire head
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Cube);
            head.name = "Luminaire_Head";
            head.transform.SetParent(lamp.transform, false);
            head.transform.localPosition = new Vector3(1.6f, 4.9f, 0f);
            head.transform.localScale = new Vector3(0.6f, 0.12f, 0.35f);
            head.GetComponent<Renderer>().sharedMaterial = mats["Mat_EmissiveLight"];
            SetStatic(head);

            // Point Light
            Light pLight = head.AddComponent<Light>();
            pLight.type = LightType.Point;
            pLight.color = new Color(1.0f, 0.94f, 0.82f);
            pLight.intensity = 2.4f;
            pLight.range = 14.0f;
            pLight.shadows = LightShadows.None;
        }

        private static void BuildBusStop(Transform parent, Vector3 pos, float yaw, Dictionary<string, Material> mats)
        {
            GameObject busStop = new GameObject("Bus_Stop_Shelter");
            busStop.transform.SetParent(parent, false);
            busStop.transform.position = pos;
            busStop.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            // Back Glass Panel
            GameObject backGlass = GameObject.CreatePrimitive(PrimitiveType.Cube);
            backGlass.name = "Back_Glass";
            backGlass.transform.SetParent(busStop.transform, false);
            backGlass.transform.localPosition = new Vector3(0f, 1.4f, -0.6f);
            backGlass.transform.localScale = new Vector3(4.0f, 2.4f, 0.1f);
            backGlass.GetComponent<Renderer>().sharedMaterial = mats["Mat_BuildingGlass"];
            SetStatic(backGlass);

            // Metal Canopy Roof
            GameObject canopy = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canopy.name = "Canopy";
            canopy.transform.SetParent(busStop.transform, false);
            canopy.transform.localPosition = new Vector3(0f, 2.7f, 0f);
            canopy.transform.localScale = new Vector3(4.4f, 0.15f, 1.8f);
            canopy.GetComponent<Renderer>().sharedMaterial = mats["Mat_Streetlamp"];
            SetStatic(canopy);

            // Interior bench
            GameObject bench = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bench.name = "Shelter_Bench";
            bench.transform.SetParent(busStop.transform, false);
            bench.transform.localPosition = new Vector3(0f, 0.45f, -0.3f);
            bench.transform.localScale = new Vector3(3.2f, 0.08f, 0.45f);
            bench.GetComponent<Renderer>().sharedMaterial = mats["Mat_BenchWood"];
            SetStatic(bench);
        }

        private static void BuildObstacles(Transform parent, Dictionary<string, Material> mats)
        {
            // 8 dangerous obstacles placed in city
            // 1. Spiked construction barricades (deal 20 damage)
            Vector3[] spikePositions = new Vector3[]
            {
                new Vector3(-6f, 0.22f, 12f),
                new Vector3(18f, 0.22f, 6f),
                new Vector3(-18f, 0.22f, -12f)
            };

            for (int i = 0; i < spikePositions.Length; i++)
            {
                BuildSpikedBarricade(parent, spikePositions[i], mats);
            }

            // 2. Electric hazard generators (deal 20 damage)
            Vector3[] electricPositions = new Vector3[]
            {
                new Vector3(-12f, 0.22f, 24f),
                new Vector3(28f, 0.22f, -12f),
                new Vector3(-28f, 0.22f, -6f)
            };

            for (int i = 0; i < electricPositions.Length; i++)
            {
                BuildElectricTrap(parent, electricPositions[i], mats);
            }

            // 3. Steam vent grates
            Vector3[] steamPositions = new Vector3[]
            {
                new Vector3(0f, 0.05f, 25f),
                new Vector3(25f, 0.05f, 0f)
            };

            for (int i = 0; i < steamPositions.Length; i++)
            {
                BuildSteamVent(parent, steamPositions[i], mats);
            }
        }

        private static void BuildSpikedBarricade(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject barricade = new GameObject("Obstacle_SpikedBarricade");
            barricade.tag = "Obstacle";
            barricade.transform.SetParent(parent, false);
            barricade.transform.position = pos;

            // Hazard Striped Beam
            GameObject beam = GameObject.CreatePrimitive(PrimitiveType.Cube);
            beam.name = "Hazard_Beam";
            beam.transform.SetParent(barricade.transform, false);
            beam.transform.localPosition = new Vector3(0f, 0.75f, 0f);
            beam.transform.localScale = new Vector3(3.2f, 0.45f, 0.25f);
            beam.GetComponent<Renderer>().sharedMaterial = mats["Mat_HazardStripe"];

            // Spikes protruding forward
            for (int i = -3; i <= 3; i++)
            {
                GameObject spike = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                spike.name = "Spike";
                spike.transform.SetParent(barricade.transform, false);
                spike.transform.localPosition = new Vector3(i * 0.45f, 0.75f, 0.4f);
                spike.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                spike.transform.localScale = new Vector3(0.08f, 0.4f, 0.08f);
                spike.GetComponent<Renderer>().sharedMaterial = mats["Mat_ObstacleMetal"];
            }

            // Damage Trigger
            BoxCollider col = barricade.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(3.4f, 1.4f, 1.2f);
            col.center = new Vector3(0f, 0.7f, 0.15f);

            barricade.AddComponent<ObstacleDamage>();
        }

        private static void BuildElectricTrap(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject trap = new GameObject("Obstacle_ElectricTrap");
            trap.tag = "Obstacle";
            trap.transform.SetParent(parent, false);
            trap.transform.position = pos;

            // Generator base box
            GameObject box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "Generator_Base";
            box.transform.SetParent(trap.transform, false);
            box.transform.localPosition = new Vector3(0f, 0.6f, 0f);
            box.transform.localScale = new Vector3(1.4f, 1.2f, 1.4f);
            box.GetComponent<Renderer>().sharedMaterial = mats["Mat_HazardStripe"];

            // Glowing coils
            GameObject coil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coil.name = "Electric_Coil";
            coil.transform.SetParent(trap.transform, false);
            coil.transform.localPosition = new Vector3(0f, 1.4f, 0f);
            coil.transform.localScale = new Vector3(0.6f, 0.4f, 0.6f);
            coil.GetComponent<Renderer>().sharedMaterial = mats["Mat_EnemyVisor"];

            // Pulsing light
            Light pLight = coil.AddComponent<Light>();
            pLight.type = LightType.Point;
            pLight.color = new Color(1f, 0.2f, 0.2f);
            pLight.intensity = 2.5f;
            pLight.range = 5.0f;

            BoxCollider col = trap.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 2.0f, 2.2f);
            col.center = new Vector3(0f, 1.0f, 0f);

            trap.AddComponent<ObstacleDamage>();
        }

        private static void BuildSteamVent(Transform parent, Vector3 pos, Dictionary<string, Material> mats)
        {
            GameObject vent = new GameObject("Obstacle_SteamVent");
            vent.tag = "Obstacle";
            vent.transform.SetParent(parent, false);
            vent.transform.position = pos;

            // Metal grate on ground
            GameObject grate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            grate.name = "Grate_Mesh";
            grate.transform.SetParent(vent.transform, false);
            grate.transform.localPosition = new Vector3(0f, 0.05f, 0f);
            grate.transform.localScale = new Vector3(2.0f, 0.1f, 2.0f);
            grate.GetComponent<Renderer>().sharedMaterial = mats["Mat_ObstacleMetal"];

            BoxCollider col = vent.AddComponent<BoxCollider>();
            col.isTrigger = true;
            col.size = new Vector3(2.2f, 1.8f, 2.2f);
            col.center = new Vector3(0f, 0.9f, 0f);

            vent.AddComponent<ObstacleDamage>();
        }

        private static void BuildCoins(Transform parent, Material matGold, List<Coin> coinList)
        {
            // Exactly 35 collectible coin locations scattered across city
            Vector3[] coinPositions = new Vector3[]
            {
                // Park & Fountain area (8 coins)
                new Vector3(18f, 0.85f, -21f),
                new Vector3(24f, 0.85f, -21f),
                new Vector3(21f, 0.85f, -18f),
                new Vector3(21f, 0.85f, -24f),
                new Vector3(16f, 0.85f, -16f),
                new Vector3(26f, 0.85f, -16f),
                new Vector3(16f, 0.85f, -26f),
                new Vector3(26f, 0.85f, -26f),

                // Commercial District / Storefronts (8 coins)
                new Vector3(14f, 0.85f, 15f),
                new Vector3(14f, 0.85f, 21f),
                new Vector3(14f, 0.85f, 27f),
                new Vector3(28f, 0.85f, 15f),
                new Vector3(28f, 0.85f, 21f),
                new Vector3(28f, 0.85f, 27f),
                new Vector3(21f, 0.85f, 14f),
                new Vector3(21f, 0.85f, 28f),

                // Residential District sidewalks (7 coins)
                new Vector3(-14f, 0.85f, -15f),
                new Vector3(-14f, 0.85f, -21f),
                new Vector3(-14f, 0.85f, -27f),
                new Vector3(-28f, 0.85f, -15f),
                new Vector3(-28f, 0.85f, -21f),
                new Vector3(-21f, 0.85f, -14f),
                new Vector3(-21f, 0.85f, -28f),

                // Office District & Alleys (6 coins)
                new Vector3(-14f, 0.85f, 15f),
                new Vector3(-14f, 0.85f, 21f),
                new Vector3(-28f, 0.85f, 15f),
                new Vector3(-28f, 0.85f, 27f),
                new Vector3(-21f, 0.85f, 14f),
                new Vector3(-21f, 0.85f, 28f),

                // Main Avenues & Bus Stops (6 coins)
                new Vector3(-6f, 0.85f, -12f),
                new Vector3(6f, 0.85f, 12f),
                new Vector3(0f, 0.85f, 10f),
                new Vector3(0f, 0.85f, -10f),
                new Vector3(-10f, 0.85f, 0f),
                new Vector3(10f, 0.85f, 0f)
            };

            for (int i = 0; i < coinPositions.Length; i++)
            {
                Coin coin = CreateCoinInstance(parent, coinPositions[i], matGold, i + 1);
                coinList.Add(coin);
            }
        }

        public static Coin CreateCoinInstance(Transform parent, Vector3 pos, Material matGold, int index)
        {
            GameObject coinObj = new GameObject($"Coin_{index}");
            coinObj.tag = "Coin";
            coinObj.transform.SetParent(parent, false);
            coinObj.transform.position = pos;

            // 3D Coin Mesh (Golden cylinder disc with bevel/rim)
            GameObject disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            disc.name = "Coin_Disc";
            disc.transform.SetParent(coinObj.transform, false);
            disc.transform.localPosition = Vector3.zero;
            disc.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            disc.transform.localScale = new Vector3(0.7f, 0.08f, 0.7f);
            Object.DestroyImmediate(disc.GetComponent<Collider>());
            disc.GetComponent<Renderer>().sharedMaterial = matGold;

            // Embossed Star / Diamond in center
            GameObject star = GameObject.CreatePrimitive(PrimitiveType.Cube);
            star.name = "Coin_Star";
            star.transform.SetParent(coinObj.transform, false);
            star.transform.localPosition = Vector3.zero;
            star.transform.localRotation = Quaternion.Euler(0f, 45f, 0f);
            star.transform.localScale = new Vector3(0.32f, 0.32f, 0.12f);
            Object.DestroyImmediate(star.GetComponent<Collider>());
            star.GetComponent<Renderer>().sharedMaterial = matGold;

            // Trigger sphere collider
            SphereCollider sc = coinObj.AddComponent<SphereCollider>();
            sc.isTrigger = true;
            sc.radius = 0.65f;

            // Coin script
            Coin coin = coinObj.AddComponent<Coin>();

            return coin;
        }

        private static void SetStatic(GameObject go)
        {
#if UNITY_EDITOR
            GameObjectUtility.SetStaticEditorFlags(go,
                StaticEditorFlags.ContributeGI |
                StaticEditorFlags.OccluderStatic |
                StaticEditorFlags.OccludeeStatic |
                StaticEditorFlags.BatchingStatic |
                StaticEditorFlags.NavigationStatic);
#endif
        }
    }
}
