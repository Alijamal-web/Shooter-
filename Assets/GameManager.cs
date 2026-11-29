using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviourPunCallbacks
{
    [SerializeField] List<Transform> spawnsWalk = new List<Transform>();
    [SerializeField] List<Transform> spawnsTurret = new List<Transform>();
    [SerializeField] List<Transform> spawns = new List<Transform>();
    [SerializeField] public TMP_Text playersText;
    GameObject[] players;
    List<string> activePlayers = new List<string>();
    int randSpawn;
    int checkPlayers = 0;
    private int previousPlayerCount;
    void Start()
    {
        //получаем рандомное число
        randSpawn = Random.Range(0, spawns.Count);
        PhotonNetwork.Instantiate("Player", spawns[randSpawn].position, spawns[randSpawn].rotation);
        Invoke("SpawnEnemy", 5f);  
        previousPlayerCount = PhotonNetwork.PlayerList.Length;
    }

    // Update is called once per frame
    private void Update()
    {
        if (PhotonNetwork.PlayerList.Length < previousPlayerCount)
        {
            ChangePlayersList();
        }
        previousPlayerCount = PhotonNetwork.PlayerList.Length;
    }
    public void SpawnEnemy()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            for (int i = 0; i < spawnsWalk.Count; i++)
            {
                PhotonNetwork.Instantiate("WalkEnemy", spawnsWalk[i].position, spawnsWalk[i].rotation);
            }
            for (int i = 0; i < spawnsTurret.Count; i++)
            {
                PhotonNetwork.Instantiate("Turret", spawnsTurret[i].position, spawnsTurret[i].rotation);
            }
        }
    } 
    [PunRPC]
    public void PlayerList()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        activePlayers.Clear();
        foreach(GameObject player in players)
        {
            if(player.GetComponent<PlayerController>().dead == false)
            {
                //добавляем его сетевое имя в список активных игроков
                activePlayers.Add(player.GetComponent<PhotonView>().Owner.NickName);             
            }
        } 
        playersText.text = "Players in game : " + activePlayers.Count.ToString();
        if (activePlayers.Count <= 1 && checkPlayers > 0)
        { 
            PlayerPrefs.SetString("Winner", activePlayers[0]);
            var enemies = GameObject.FindGameObjectsWithTag("enemy");
            //Перебираем всех врагов в массиве
            foreach (GameObject enemy in enemies)
            {
                //Всем врагам вычитаем 100HP(если у твоих врагов больше HP, то измени кол-во отнимаемых HP)
                enemy.GetComponent<Enemy>().ChangeHealth(100);
            }
            Invoke("EndGame", 5f);
        }
        checkPlayers++;
    }  
    public void ChangePlayersList()
    {
        photonView.RPC("PlayerList", RpcTarget.All);   
    }
    void EndGame()
    {        
        PhotonNetwork.LoadLevel("Lobby");        
    }
    public void ExitGame()
    {
        PhotonNetwork.LeaveRoom();
    }
    public override void OnLeftRoom()
    {
        SceneManager.LoadScene(0);
        ChangePlayersList();
    }   
}
