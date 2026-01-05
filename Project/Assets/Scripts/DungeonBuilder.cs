using System.Collections;
using System.Collections.Generic;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DungeonBuilder : MonoBehaviour
{
    public List<GameObject> m_PartList;
    public int m_Count = 1;
    public float m_Spacing = 0.0f;

    public GameObject m_WallNorthPrefab;
    public GameObject m_WallSouthPrefab;
    public GameObject m_WallEastPrefab;
    public GameObject m_WallWestPrefab;

    public GameObject m_CorridorVerticalPrefab;   // for North/South connection
    public GameObject m_CorridorHorizontalPrefab; // for East/West connection

    

    private Dictionary<Vector2Int, GameObject> placedRooms = new Dictionary<Vector2Int, GameObject>();
    private Vector2Int farthestRoomPos = Vector2Int.zero;

    private Dictionary<EnemyDifficulty, int> minRequiredEnemies = new()
{
    { EnemyDifficulty.Trivial, 2 },
    { EnemyDifficulty.Easy, 2 },
    { EnemyDifficulty.Medium, 2 },
    { EnemyDifficulty.Hard, 2 }
};

    private Dictionary<EnemyDifficulty, int> spawnedEnemiesCount = new()
{
    { EnemyDifficulty.Trivial, 0 },
    { EnemyDifficulty.Easy, 0 },
    { EnemyDifficulty.Medium, 0 },
    { EnemyDifficulty.Hard, 0 }
};

    // Direction constants
    private readonly Vector2Int NORTH = new Vector2Int(0, 1);
    private readonly Vector2Int SOUTH = new Vector2Int(0, -1);
    private readonly Vector2Int EAST = new Vector2Int(1, 0);
    private readonly Vector2Int WEST = new Vector2Int(-1, 0);

    
    [Header("Enemy Prefabs by Difficulty")]
    public List<GameObject> allEnemyPrefabs;
    private Dictionary<EnemyDifficulty, List<GameObject>> enemyPoolByDifficulty = new();

    [Header("Other Prefabs")]
    // portal at final boss stage
    public GameObject portalPrefab;

    // coins to generate at first 3room
    public GameObject coinsPrefab;

    // silver lock
    public GameObject goldDoorPrefab;
    public GameObject portalNorthPrefab;
    public GameObject portalSouthPrefab;
    public GameObject portalEastPrefab;
    public GameObject portalWestPrefab;

    public GameObject treasureChestPrefab;
    public GameObject shopWallPrefab;

  

    void Start()
    {
        // build rooms
        BuildDungeon();
        FindFarthestRoom();

        // connect rooms
        ConnectRoomsWithCorridors();

        // block rooms with no neighbors
        CoverUnconnectedDoors();

        // difficulty of enemy
        CategorizeEnemies();

        // spawn enemy
        SpawnEnemies(); 
    }

    private void BuildDungeon()
    {
        Queue<Vector2Int> frontier = new Queue<Vector2Int>();
        Vector2Int startPos = Vector2Int.zero;

        // Place starting room
        PlaceRoom(startPos);
        frontier.Enqueue(startPos);

        int roomsPlaced = 1;

        while (roomsPlaced < m_Count && frontier.Count > 0)
        {
            Vector2Int currentPos = frontier.Dequeue();
            GameObject currentRoom = placedRooms[currentPos];
            RoomData data = currentRoom.GetComponent<RoomData>();

            TryDirection(currentPos, data.m_DoorN, new Vector2Int(0, 1), ref roomsPlaced, frontier); // North
            TryDirection(currentPos, data.m_DoorS, new Vector2Int(0, -1), ref roomsPlaced, frontier); // South
            TryDirection(currentPos, data.m_DoorE, new Vector2Int(1, 0), ref roomsPlaced, frontier); // East
            TryDirection(currentPos, data.m_DoorW, new Vector2Int(-1, 0), ref roomsPlaced, frontier); // West
        }
    }

    private void FindFarthestRoom()
    {
        Vector2Int start = Vector2Int.zero;
        float maxDistance = 0f;

        foreach (var kvp in placedRooms)
        {
            Vector2Int pos = kvp.Key;
            float distance = Vector2Int.Distance(start, pos);

            if (distance > maxDistance)
            {
                maxDistance = distance;
                farthestRoomPos = pos;
            }
        }
    }


    private void TryDirection(Vector2Int from, bool doorOpen, Vector2Int dir, ref int roomsPlaced, Queue<Vector2Int> frontier)
    {
        if (!doorOpen) return;

        Vector2Int newPos = from + dir;
        if (placedRooms.ContainsKey(newPos)) return;

        GameObject room = PlaceRoom(newPos);
        if (room == null) return; // Couldn't place a compatible room

        // Confirm doors align
        RoomData neighborData = room.GetComponent<RoomData>();
        bool isCompatible = false;

        if (dir == NORTH && neighborData.m_DoorS) isCompatible = true;
        if (dir == SOUTH && neighborData.m_DoorN) isCompatible = true;
        if (dir == EAST && neighborData.m_DoorW) isCompatible = true;
        if (dir == WEST && neighborData.m_DoorE) isCompatible = true;

        if (!isCompatible)
        {
            Destroy(room);
            placedRooms.Remove(newPos);
            return;
        }

        frontier.Enqueue(newPos);
        roomsPlaced++;
    }

    private GameObject PlaceRoom(Vector2Int gridPos)
    {
        // Identify directions where neighbors exist
        bool hasNorth = placedRooms.ContainsKey(gridPos + NORTH);
        bool hasSouth = placedRooms.ContainsKey(gridPos + SOUTH);
        bool hasEast = placedRooms.ContainsKey(gridPos + EAST);
        bool hasWest = placedRooms.ContainsKey(gridPos + WEST);

        List<GameObject> validParts = new List<GameObject>();

        foreach (var prefab in m_PartList)
        {
            RoomData roomData = prefab.GetComponent<RoomData>();

            if (roomData == null)
                continue;

            // Only accept prefabs that have doors to match neighbors
            bool valid = true;
            if (hasNorth && (!roomData.m_DoorS || !placedRooms[gridPos + NORTH].GetComponent<RoomData>().m_DoorN))
                valid = false;
            if (hasSouth && (!roomData.m_DoorN || !placedRooms[gridPos + SOUTH].GetComponent<RoomData>().m_DoorS))
                valid = false;
            if (hasEast && (!roomData.m_DoorW || !placedRooms[gridPos + EAST].GetComponent<RoomData>().m_DoorE))
                valid = false;
            if (hasWest && (!roomData.m_DoorE || !placedRooms[gridPos + WEST].GetComponent<RoomData>().m_DoorW))
                valid = false;

            if (valid)
                validParts.Add(prefab);
        }

        if (validParts.Count == 0)
        {
            //Debug.LogWarning($"No valid room prefab found for position {gridPos}");
            return null;
        }

        var partToSpawn = validParts[Random.Range(0, validParts.Count)];
        Vector3 worldPos = new Vector3(gridPos.x * m_Spacing, gridPos.y * m_Spacing, 0);
        GameObject room = Instantiate(partToSpawn, worldPos, Quaternion.identity);
        placedRooms.Add(gridPos, room);

        return room;
    }

    private void ConnectRoomsWithCorridors()
    {
        foreach (var kvp in placedRooms)
        {
            Vector2Int pos = kvp.Key;
            GameObject currentRoom = kvp.Value;
            RoomData data = currentRoom.GetComponent<RoomData>();

            // Check each direction
            TryCorridor(pos, data.m_DoorN, NORTH, m_CorridorVerticalPrefab, "N");
            TryCorridor(pos, data.m_DoorS, SOUTH, m_CorridorVerticalPrefab, "S");
            TryCorridor(pos, data.m_DoorE, EAST, m_CorridorHorizontalPrefab, "E");
            TryCorridor(pos, data.m_DoorW, WEST, m_CorridorHorizontalPrefab, "W");
        }
    }

    private void TryCorridor(Vector2Int from, bool hasDoor, Vector2Int dir, GameObject corridorPrefab, string dirLabel)
    {
        if (!hasDoor) return;

        Vector2Int neighborPos = from + dir;
        if (!placedRooms.ContainsKey(neighborPos)) return;

        RoomData neighborData = placedRooms[neighborPos].GetComponent<RoomData>();

        // Check that neighbor has a door facing back
        bool doorsAlign =
            (dirLabel == "N" && neighborData.m_DoorS) ||
            (dirLabel == "S" && neighborData.m_DoorN) ||
            (dirLabel == "E" && neighborData.m_DoorW) ||
            (dirLabel == "W" && neighborData.m_DoorE);

        if (!doorsAlign) return;

        

        Vector3 offset = Vector3.zero;
        float half = m_Spacing / 2f;

        switch (dirLabel)
        {
            case "N": offset = new Vector3(0, half, 0); break;
            case "S": offset = new Vector3(0, -half, 0); break;
            case "E": offset = new Vector3(half, 0, 0); break;
            case "W": offset = new Vector3(-half, 0, 0); break;
        }

        Vector3 fromWorld = placedRooms[from].transform.position;
        Vector3 corridorPos = fromWorld + offset;
        Instantiate(corridorPrefab, corridorPos, Quaternion.identity);
    }

    private void CoverUnconnectedDoors()
    {
        foreach (var kvp in placedRooms)
        {
            Vector2Int pos = kvp.Key;
            Vector3 worldPos = kvp.Value.transform.position;
            RoomData data = kvp.Value.GetComponent<RoomData>();

            // NORTH
            if (data.m_DoorN)
            {
                bool noNeighbor = !placedRooms.ContainsKey(pos + NORTH);
                bool neighborNoDoor = noNeighbor ? true : !placedRooms[pos + NORTH].GetComponent<RoomData>().m_DoorS;
                if (neighborNoDoor)
                    Instantiate(m_WallNorthPrefab, worldPos, Quaternion.identity);
            }

            // SOUTH
            if (data.m_DoorS)
            {
                bool noNeighbor = !placedRooms.ContainsKey(pos + SOUTH);
                bool neighborNoDoor = noNeighbor ? true : !placedRooms[pos + SOUTH].GetComponent<RoomData>().m_DoorN;
                if (neighborNoDoor)
                    Instantiate(m_WallSouthPrefab, worldPos, Quaternion.identity);
            }

            // EAST
            if (data.m_DoorE)
            {
                bool noNeighbor = !placedRooms.ContainsKey(pos + EAST);
                bool neighborNoDoor = noNeighbor ? true : !placedRooms[pos + EAST].GetComponent<RoomData>().m_DoorW;
                if (neighborNoDoor)
                    Instantiate(m_WallEastPrefab, worldPos, Quaternion.identity);
            }

            // WEST
            if (data.m_DoorW)
            {
                bool noNeighbor = !placedRooms.ContainsKey(pos + WEST);
                bool neighborNoDoor = noNeighbor ? true : !placedRooms[pos + WEST].GetComponent<RoomData>().m_DoorE;
                if (neighborNoDoor)
                    Instantiate(m_WallWestPrefab, worldPos, Quaternion.identity);
            }
        }
    }

    private void SpawnCoins(Vector3 roomPos, int count)
    {
        //Debug.Log("coins spawned");
        float spacing = 1.0f; // distance between coins
        Vector3 coinScale = new Vector3(0.2f, 0.2f, 1f);

        for (int i = 0; i < count; i++)
        {
            // Offset coins in a line
            Vector3 offset = new Vector3((i - (count - 1) / 2f) * spacing, -1f, 0); // Centered horizontally
            
            GameObject coin = Instantiate(coinsPrefab, roomPos + offset, Quaternion.identity);

            coin.transform.localScale = coinScale;
        }
    }

    private void CategorizeEnemies()
    {
        enemyPoolByDifficulty.Clear();

        foreach (GameObject enemyPrefab in allEnemyPrefabs)
        {
            EnemyData data = enemyPrefab.GetComponent<EnemyData>();
            if (data == null)
            {
                Debug.LogWarning($"{enemyPrefab.name} has no EnemyData component!");
                continue;
            }

            if (!enemyPoolByDifficulty.ContainsKey(data.difficulty))
                enemyPoolByDifficulty[data.difficulty] = new List<GameObject>();

            enemyPoolByDifficulty[data.difficulty].Add(enemyPrefab);
        }
    }

    private GameObject GetRandomEnemyByDifficulty(EnemyDifficulty difficulty)
    {
        if (enemyPoolByDifficulty.TryGetValue(difficulty, out var list) && list.Count > 0)
            return list[Random.Range(0, list.Count)];

        return null;
    }

    // spawn enemies method
    private void SpawnEnemies()
    {
        int totalRooms = placedRooms.Count;
        int roomIndex = 0;

        foreach (var kvp in placedRooms)
        {
            Vector3 roomPos = kvp.Value.transform.position;
            //SpawnCoins(roomPos);
            if (roomIndex < 3)
            {
                SpawnCoins(roomPos, 3);
            }
            else
            {
                // Other rooms, 1 coins each
                SpawnCoins(roomPos, 1);
            }

            // to spawn shop in first room
            if (roomIndex == 0)  
            {
                SpawnChestWithWalls(roomPos);
            
                // Spawn only trivial enemies in room 1
                int enemyCount = Random.Range(2, 4);
                for (int i = 0; i < enemyCount; i++)
                {
                    GameObject trivialEnemy = GetRandomEnemy(EnemyDifficulty.Trivial);
                    if (trivialEnemy != null)
                    {
                        Vector3 offset = new Vector3(Random.Range(-1.5f, 6.5f), Random.Range(-1.5f, 6.5f), 0);
                        Instantiate(trivialEnemy, roomPos + offset, Quaternion.identity);

                        if (spawnedEnemiesCount.ContainsKey(EnemyDifficulty.Trivial))
                            spawnedEnemiesCount[EnemyDifficulty.Trivial]++;
                    }
                }
            }

            // boss room
            if (kvp.Key == farthestRoomPos)
            {
                // Final room spawn 1 Boss
                GameObject boss = GetRandomEnemy(EnemyDifficulty.Boss);
                if (boss != null)
                {
                    Vector3 bossOffset = new Vector3(2f, 1f, 0f);
                    Instantiate(boss, roomPos + bossOffset, Quaternion.identity);
                }
                    
                // spawn enemy with boss
                List<EnemyDifficulty> minionDifficulties = new List<EnemyDifficulty> { EnemyDifficulty.Medium, EnemyDifficulty.Hard };
               

                // spawn portal in final room
                if (portalPrefab != null && portalNorthPrefab && portalSouthPrefab && portalEastPrefab && portalWestPrefab && goldDoorPrefab)
                {
                    Vector3 portalPos = roomPos + new Vector3(0.5f, 0, 0); // place portal pos
                    Instantiate(portalPrefab, portalPos, Quaternion.identity);

                    // place surrounding walls around portal
                    Instantiate(portalNorthPrefab, portalPos + new Vector3(0, 1.5f, 0), Quaternion.identity);
                    Instantiate(portalSouthPrefab, portalPos + new Vector3(0, -1.5f, 0), Quaternion.identity);
                    Instantiate(portalEastPrefab, portalPos + new Vector3(1.5f, 0, 0), Quaternion.identity);

                    // place locked door to the west of the portal
                    Instantiate(goldDoorPrefab, portalPos + new Vector3(-1.5f, 0, 0), Quaternion.Euler(0, 0, 90));
                }

               
            }
            else if (roomIndex != 0)
            {
                // Regular rooms 2-4 enemies
                int enemyCount = Random.Range(3, 5);
                List<EnemyDifficulty> allowedDifficulties = GetAllowedDifficulties(roomIndex, totalRooms - 1);
                EnemyDifficulty currentDifficulty = allowedDifficulties[allowedDifficulties.Count - 1];

                int spawnedInRoom = 0;

                // check if any minimum required enemies still need to be spawned
                foreach (var pair in minRequiredEnemies)
                {
                    if (spawnedEnemiesCount[pair.Key] < pair.Value)
                    {
                        GameObject forcedEnemy = GetRandomEnemy(pair.Key);
                        if (forcedEnemy != null)
                        {
                            Vector3 offset = new Vector3(Random.Range(-1f, 7.5f), Random.Range(-1.5f, 4.5f), 0);
                            Instantiate(forcedEnemy, roomPos + offset, Quaternion.identity);
                            spawnedEnemiesCount[pair.Key]++;
                            spawnedInRoom++;

                            if (spawnedInRoom >= enemyCount)
                                break;
                        }
                    }
                }

                // Fill remaining enemy slots
                for (int i = spawnedInRoom; i < enemyCount; i++)
                {
                    GameObject enemy = GetRandomEnemyFromDifficulties(allowedDifficulties);
                    if (enemy == null) continue;

                    EnemyData data = enemy.GetComponent<EnemyData>();
                    if (data != null && spawnedEnemiesCount.ContainsKey(data.difficulty))
                        spawnedEnemiesCount[data.difficulty]++;

                    Vector3 offset = new Vector3(Random.Range(-1f, 8f), Random.Range(-1.5f, 8f), 0);
                    Instantiate(enemy, roomPos + offset, Quaternion.identity);
                }
            }
                roomIndex++;
        }
    }

    private void SpawnChestWithWalls(Vector3 roomPos)
    {
        Vector3 chestPos = roomPos + new Vector3(0, 0, 0);  
        GameObject chest = Instantiate(treasureChestPrefab, chestPos, Quaternion.identity);

        Instantiate(shopWallPrefab, chestPos + new Vector3(0, -1.5f, 0), Quaternion.identity);
        
    }

    private GameObject GetRandomEnemy(EnemyDifficulty difficulty)
    {
        if (enemyPoolByDifficulty.TryGetValue(difficulty, out var pool) && pool.Count > 0)
            return pool[Random.Range(0, pool.Count)];

        return null;
    }

    private List<EnemyDifficulty> GetAllowedDifficulties(int index, int total)
    {
        float t = (float)index / Mathf.Max(1, total - 1);

        List<EnemyDifficulty> difficulties = new();

        if (t < 0.2f)
        {
            difficulties.Add(EnemyDifficulty.Trivial);
        }
        else if (t < 0.4f)
        {
            //difficulties.Add(EnemyDifficulty.Trivial);
            difficulties.Add(EnemyDifficulty.Easy);
        }
        else if (t < 0.7f)
        {
            //difficulties.Add(EnemyDifficulty.Trivial);
            //difficulties.Add(EnemyDifficulty.Easy);
            difficulties.Add(EnemyDifficulty.Medium);
        }
        else
        {
            //difficulties.Add(EnemyDifficulty.Trivial);
            difficulties.Add(EnemyDifficulty.Easy);
            //difficulties.Add(EnemyDifficulty.Medium);
            difficulties.Add(EnemyDifficulty.Hard);
        }

        return difficulties;
    }

    // get a random enemy from a list of difficulty levels
    private GameObject GetRandomEnemyFromDifficulties(List<EnemyDifficulty> allowed)
    {
        List<GameObject> combined = new();

        foreach (var difficulty in allowed)
        {
            if (enemyPoolByDifficulty.TryGetValue(difficulty, out var pool))
            {
                combined.AddRange(pool);
            }
        }

        if (combined.Count == 0)
            return null;

        return combined[Random.Range(0, combined.Count)];
    }

}
