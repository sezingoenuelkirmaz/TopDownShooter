using UnityEngine;
using UnityEngine.Tilemaps;

public class DungeonGenerator : MonoBehaviour{

[SerializeField] private int width = 50;
[SerializeField] private int height = 30;
[SerializeField, Range(0, 100)] private int fillPercent = 45; 
[SerializeField] private int seed;
[SerializeField] private bool useRandomSeed = true;
[SerializeField] private Tilemap groundTilemap;
[SerializeField] private Tilemap wallTilemap;
[SerializeField] private TileBase floorTile;
[SerializeField] private TileBase wallTile;

    // 1. Ayarlar (Inspector'da görünsün: [SerializeField])
    //    width, height, fillPercent, seed, useRandomSeed
private int [,] map;

private const int Wall = 1;
private const int Floor = 0;
    // 2. Haritanın planı
    //    int[,] map

    void Start()
    {
        GenerateMap();

                // calls GenerateMap();

    }

    void GenerateMap()
    {
        // map'i width x height boyutunda oluştur
        // RandomFill'i çağır
        map = new int[width , height];
        RandomFill();
        DrawMap();
        
    }


    void RandomFill()
    {
        // useRandomSeed işaretliyse seed'i DateTime.Now.Ticks'ten al
        // seed ile bir System.Random oluştur
        // iki for döngüsüyle her kareyi gez:
        //     rastgele sayı (0–99) < fillPercent ise 1 (duvar), değilse 0 (zemin)

        if ( useRandomSeed )
        {
            seed = System.Environment.TickCount;
        }
    // System.Random is a pseudo-random number generator. A fixed formula uses the seed to calculate a sequence of numbers. Same seed, same sequence, so the same map
        
        System.Random rng = new System.Random(seed) ;
        
        // create map within the given rage
        for ( int x =0; x<width; x++)
        {
            for ( int y = 0; y < height; y++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    map[x , y] = Wall;
                }
                else
                // else= if x and y s are not any corners
                {
                    if (rng.Next(0 , 100) < fillPercent)
                    {
                        map[x , y] = Wall;
                    } else
                    {
                        map[x , y] = Floor;
                    }

                }

            }
        }

    }

    void DrawMap()
    {
        groundTilemap.ClearAllTiles();
        wallTilemap.ClearAllTiles();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);

                groundTilemap.SetTile(pos, floorTile) ;
                //fill all with floor tiles first for a satisfactory apparence
            

                if (map[x, y] == Wall)
                {
                    wallTilemap.SetTile(pos, wallTile);
                }
            }
        }
    }






}
