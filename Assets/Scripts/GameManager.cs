using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    [Header("Ships")]
    public GameObject[] ships;
    public EnemyScript enemyScript;
    public ShipScript shipScript;
    public List<int[]> enemyShips;
    private int shipIndex = 0;
    public List<TileScript> allTileScripts;    

    [Header("HUD")]
    public Button nextBtn;
    public Button replayBtn;
    public Text topText;
    public Text playerShipText;
    public Text enemyShipText;
    public GameObject skill;

    [Header("Objects")]
    public GameObject missilePrefab;
    public GameObject enemyMissilePrefab;
    public GameObject firePrefab;
    public GameObject woodDock;

    private bool setupComplete = false;
    public bool playerTurn = true;
    
    private List<GameObject> playerFires = new List<GameObject>();
    private List<GameObject> enemyFires = new List<GameObject>();
    
    private int enemyShipCount = 5;
    private int playerShipCount = 5;

    public bool SkillUse;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    // Start is called before the first frame update
    void Start()
    {
        shipScript = ships[shipIndex].GetComponent<ShipScript>();
        nextBtn.onClick.AddListener(() => NextShipClicked());
        replayBtn.onClick.AddListener(() => ReplayClicked());
        enemyShips = enemyScript.PlaceEnemyShips();
        SoundManager.Instance.PlayBGMSound("Main", 1f);
    }

    private void NextShipClicked()
    {
        float yRotation = ships[shipIndex].transform.eulerAngles.y;

        if (yRotation > 45 && yRotation <= 135)
        {
            shipScript.Ver();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, -90f);
        }
        else if (yRotation > 135 && yRotation <= 225)
        {
            shipScript.HO();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 0);
        }
        else if (yRotation > 225 && yRotation <= 315)
        {
            shipScript.Ver();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 90f);
        }
        else
        {
            shipScript.HO();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 180);
        }
        shipScript.ClearTileList();
        RaycastHit hit;
        if (Physics.Raycast(ships[shipIndex].transform.position, Vector3.down, out hit, 4, LayerMask.GetMask("tile")))
        {
            GameObject tile = hit.collider.gameObject;
            PlaceShip(tile);
            shipScript.SetClickedTile(tile);
            Debug.Log(hit.collider.name);
        }
        Invoke("boat", 1);
        
        
        
    }

    private void boat()
    {
        float yRotation = ships[shipIndex].transform.eulerAngles.y;

        if (yRotation > 45 && yRotation <= 135)
        {
            shipScript.Ver();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, -90f);
        }
        else if (yRotation > 135 && yRotation <= 225)
        {
            shipScript.HO();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 0);
        }
        else if (yRotation > 225 && yRotation <= 315)
        {
            shipScript.Ver();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 90f);
        }
        else
        {
            shipScript.HO();
            shipScript.transform.rotation = Quaternion.Euler(-90, 180, 180);
        }

        if (!shipScript.OnGameBoard())
        {
            shipScript.FlashColor(Color.red);
        }
        else
        {
            if (!setupComplete)
            {
                ships[shipIndex].GetComponent<MoveShip>().enabled = false;
                shipScript.GetComponent<Rigidbody>().isKinematic = true;
                shipScript.GetComponent<MoveShip>().camera.SetActive(false);
                shipIndex++;
                if (shipIndex >= ships.Length)
                {
                    nextBtn.gameObject.SetActive(false);
                    skill.SetActive(true);
                    woodDock.SetActive(false);
                    topText.text = "적 타일을 맞춰보세요.";
                    setupComplete = true;
                    SoundManager.Instance.PlayBGMSound("Battle", 1f);

                    for (int i = 0; i < ships.Length; i++) ships[i].SetActive(false);
                }
                else
                {
                    ships[shipIndex].GetComponent<MoveShip>().enabled = true;
                    shipScript = ships[shipIndex].GetComponent<ShipScript>();
                    shipScript.FlashColor(Color.yellow);
                }
                    
            }
            
        }
    }

    public void TileClicked(GameObject tile)
    {
        if(setupComplete && playerTurn)
        {
            Vector3 tilePos = tile.transform.position;
            tilePos.y += 15;
            //playerTurn = false;
            Instantiate(missilePrefab, tilePos, missilePrefab.transform.rotation);
            SoundManager.Instance.PlaySFXSound("SFXRocketLaunch", 1f);
        }
    }

    private void PlaceShip(GameObject tile)
    {
        shipScript = ships[shipIndex].GetComponent<ShipScript>();
        shipScript.ClearTileList();
        Vector3 newVec = shipScript.GetOffsetVec(tile.transform.position);
        ships[shipIndex].transform.localPosition = newVec;
    }

    void RotateClicked()
    {
        shipScript.RotateShip();
    }

    public void CheckHit(GameObject tile)
    {
        int tileNum = Int32.Parse(Regex.Match(tile.name, @"\d+").Value);
        int hitCount = 0;
        Debug.Log("[CheckHit] tileNum Value = " + Regex.Match(tile.name, @"\d+").Value);
        Debug.Log("[CheckHit] tileNum = "+tileNum);
        foreach(int[] tileNumArray in enemyShips)
        {
            if (tileNumArray.Contains(tileNum))
            {
                SoundManager.Instance.PlaySFXSound("SFXRocketLaunch", 1f);

                for (int i = 0; i < tileNumArray.Length; i++)
                {
                    if (tileNumArray[i] == tileNum)
                    {
                        tileNumArray[i] = -5;
                        hitCount++;
                    }
                    else if (tileNumArray[i] == -5)
                    {
                        hitCount++;
                    }
                }
                if (hitCount == tileNumArray.Length)
                {
                    enemyShipCount--;
                    topText.text = "침몰!!!!!!";
                    enemyFires.Add(Instantiate(firePrefab, tile.transform.position, Quaternion.identity));
                    tile.GetComponent<TileScript>().SetTileColor(1, new Color32(68, 0, 0, 255));
                    tile.GetComponent<TileScript>().SwitchColors(1);
                    tile.GetComponent<TileScript>().isHit = true;
                    if (enemyShipCount < 1)
                    {
                        enemyShipText.text = enemyShipCount.ToString();
                        GameOver("당신의 승리!!");
                    }
                }
                else
                {
                    topText.text = "맞았다!!";
                    tile.GetComponent<TileScript>().SetTileColor(1, new Color32(255, 0, 0, 255));
                    tile.GetComponent<TileScript>().SwitchColors(1);
                    tile.GetComponent<TileScript>().isHit = true;
                }
                break;
            }
            
        }
        if(hitCount == 0)
        {
            tile.GetComponent<TileScript>().SetTileColor(1, new Color32(38, 57, 76, 255));
            tile.GetComponent<TileScript>().SwitchColors(1);
            topText.text = "놓쳤습니다.거기에는 배가 없습니다.";
            tile.GetComponent<TileScript>().isHit = true;
            Invoke("EndPlayerTurn", 1.0f);
        }
        
    }

    public void EnemyHitPlayer(Vector3 tile, int tileNum, GameObject hitObj)
    {
        enemyScript.MissileHit(tileNum);
        tile.y += 0.2f;
        playerFires.Add(Instantiate(firePrefab, tile, Quaternion.identity));
        if (hitObj.GetComponent<ShipScript>().HitCheckSank())
        {
            playerShipCount--;
            playerShipText.text = playerShipCount.ToString();
            enemyScript.SunkPlayer();
        }
    }

    private void EndPlayerTurn()
    {
        for (int i = 0; i < ships.Length; i++) ships[i].SetActive(true);
        foreach (GameObject fire in playerFires) fire.SetActive(true);
        foreach (GameObject fire in enemyFires) fire.SetActive(false);
        enemyShipText.text = enemyShipCount.ToString();
        topText.text = "적 턴";
        enemyScript.NPCTurn();
        ColorAllTiles(0);
        if (playerShipCount < 1) GameOver("적의 승리!!!");
    }

    public void EndEnemyTurn()
    {
        for (int i = 0; i < ships.Length; i++) ships[i].SetActive(false);
        foreach (GameObject fire in playerFires) fire.SetActive(false);
        foreach (GameObject fire in enemyFires) fire.SetActive(true);
        playerShipText.text = playerShipCount.ToString();
        topText.text = "타일 선택";
        playerTurn = true;
        ColorAllTiles(1);
        if (enemyShipCount < 1) GameOver("당신의 승리!!");
    }

    private void ColorAllTiles(int colorIndex)
    {
        foreach (TileScript tileScript in allTileScripts)
        {
            tileScript.SwitchColors(colorIndex);
        }
    }

    void GameOver(string winner)
    {
        topText.text = "게임오버: " + winner;
        replayBtn.gameObject.SetActive(true);
        playerTurn = false;
    }

    void ReplayClicked()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }


}
