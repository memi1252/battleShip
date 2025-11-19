using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class skill : MonoBehaviour
{
    public GameManager gameManager;
    public Text skillCountText;
    private int skillcount = 999;
    private List<GameObject> ShowTiles = new List<GameObject>();
    private List<int> ShowNumbers = new List<int>();
    private void Awake()
    {
	
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.G))
        {
            UseSkill();
        }

        if (skillcount >= 1)
        {
            skillCountText.text = $"스킬 남은 횟수: {skillcount}";
        }
        else
        {
            skillCountText.text = $"스킬 사용 불가";
        }
        
    }

    public void UseSkill()
    {
        if (skillcount <= 0) return;
        skillcount--;
        gameManager.SkillUse = true;
        bool hit = false;
        int count = 0;
        int maxindex = 4;
        for (int j = 0; j < maxindex; j++)
        {
            int tileNum;
            do
            {
                tileNum = Random.Range(1, gameManager.allTileScripts.Count+1);
            } while (ShowNumbers.Contains(tileNum));
            int hitCount =0;
            foreach(int[] tileNumArray in gameManager.enemyShips)
            {
                if (tileNumArray.Contains(tileNum))
                {
                    for (int i = 0; i < tileNumArray.Length; i++)
                    {
                        if (tileNumArray[i] == tileNum)
                        {
                            hitCount++;
                        }
                    }
                    if (hitCount >= 1)
                    {
                        if (hit)
                        {
                            hitCount = -1;
                            maxindex++;
                            
                        }
                        else
                        {
                            GameObject tile = gameManager.allTileScripts[tileNum-1].gameObject;
                            if (tile.GetComponent<TileScript>().isHit)
                            {
                                maxindex++;
                            }
                            else
                            {
                                hit = true;
                                Debug.Log("찐" + tileNum);
                                tile.GetComponent<TileScript>().SetTileColor(3, new Color32(100, 0, 123, 255));
                                tile.GetComponent<TileScript>().SwitchColors(3);
                                ShowTiles.Add(tile);
                                ShowNumbers.Add(maxindex);
                            }

                            
                        }
                        
                    }
                    break;
                }
            
            }
            if(hitCount == 0)
            {
                GameObject tile = gameManager.allTileScripts[tileNum-1].gameObject;
                if (tile.GetComponent<TileScript>().isHit)
                {
                    maxindex++;
                }
                else
                {
                    if (count < 3)
                    {
                        Debug.Log("짭" + tileNum);
                        tile.GetComponent<TileScript>().SetTileColor(3, new Color32(100, 0, 123, 255));
                        tile.GetComponent<TileScript>().SwitchColors(3);
                        ShowTiles.Add(tile);
                        ShowNumbers.Add(maxindex);
                    }
                    count++;
                    if (j == maxindex - 1 && !hit)
                    {
                        maxindex++;
                    }
                }
                    
            }
            
        }
        gameManager.topText.text = "탐지 스킬사용";
        StartCoroutine(Reset());
    }

    IEnumerator Reset()
    {
        yield return new WaitForSeconds(3f);
        gameManager.SkillUse = false;
        if(gameManager.playerTurn)
            gameManager.topText.text = "타일 선택";
        else
            gameManager.topText.text = "적의 턴";
        foreach (var tile in ShowTiles)
        {
            tile.GetComponent<TileScript>().SetTileColor(5, new Color32(204, 204, 204, 50));
            tile.GetComponent<TileScript>().SwitchColors(5);
        }
        ShowTiles.Clear();
        ShowNumbers.Clear();
    }
}
