using UnityEngine;

public class MediterraneanIslandGenerator_4Tiles : MonoBehaviour
{
    public int terrainSize = 200; // dimensione di ciascun terrain
    public int tilesPerSide = 2;  // 2x2 = 4 tiles
    public float heightScale = 20f;

    private Terrain[,] terrains;

    void Start()
    {
        GenerateLargeIsland();
    }

    void GenerateLargeIsland()
    {
        terrains = new Terrain[tilesPerSide, tilesPerSide];

        for (int x = 0; x < tilesPerSide; x++)
        {
            for (int z = 0; z < tilesPerSide; z++)
            {
                terrains[x, z] = CreateTerrainTile(x, z);
            }
        }
    }

    Terrain CreateTerrainTile(int xIndex, int zIndex)
    {
        GameObject terrainObj = new GameObject("Terrain_" + xIndex + "_" + zIndex);
        terrainObj.transform.position = new Vector3(xIndex * terrainSize, 0, zIndex * terrainSize);

        Terrain terrain = terrainObj.AddComponent<Terrain>();
        TerrainData data = new TerrainData();
        data.heightmapResolution = terrainSize + 1;
        data.size = new Vector3(terrainSize, heightScale, terrainSize);
        terrain.terrainData = data;
        terrainObj.AddComponent<TerrainCollider>().terrainData = data;

        LoadTerrainLayers(terrain);

        GenerateHeights(data);

        return terrain;
    }

    void LoadTerrainLayers(Terrain terrain)
    {
        // Carica tutti i TerrainLayer dalla sottocartella
        TerrainLayer[] layers = Resources.LoadAll<TerrainLayer>("TerrainSampleAssets/TerrainLayers");

        if (layers.Length == 0)
        {
            Debug.LogWarning("Nessun TerrainLayer trovato nella cartella 'TerrainSampleAssets/TerrainLayers'");
            return;
        }

        terrain.terrainData.terrainLayers = layers;
    }

    void GenerateHeights(TerrainData data)
    {
        int resolution = data.heightmapResolution;
        float[,] heights = new float[resolution, resolution];

        for (int x = 0; x < resolution; x++)
        {
            for (int z = 0; z < resolution; z++)
            {
                heights[x, z] = Mathf.PerlinNoise((x + Random.Range(0f, 1000f)) * 0.01f, (z + Random.Range(0f, 1000f)) * 0.01f) * 0.3f;
            }
        }

        data.SetHeights(0, 0, heights);
    }
}
