using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class PlayerController : MonoBehaviourPunCallbacks
{
    [SerializeField] GameObject damageUi;
    [SerializeField] float shiftSpeed = 10f;
    [SerializeField] float jumpForce = 7f;
    [SerializeField] float movementSpeed = 5f;
    [SerializeField] float noShift = 5f;
    [SerializeField] Animator anim;
    [SerializeField] GameObject pistol, rifle, miniGun;
    [SerializeField] Image pistolUI, rifleUI, miniGunUI, cusror;
    [SerializeField] AudioSource characterSounds;
    [SerializeField] AudioClip jump;    
    bool isPistol, isRifle, isMiniGun, isNoWeapon;
    bool isGrounded = true;
    float currentSpeed;
    Rigidbody rb;
    Vector3 direction;
    private int health;
    TextUpdate textUpdate;

    public enum Weapons
    {
        None,
        Pistol,
        Rifle,
        MiniGun
    }
    Weapons weapons = Weapons.None;

    public bool dead;
    GameManager gameManager;
    void Start()
    {
        gameManager = FindObjectOfType<GameManager>();
        gameManager.ChangePlayersList();


        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        currentSpeed = movementSpeed;
        health = 100;
        if (!photonView.IsMine)
        {
            //Находим камеру в иерархии игрока и отключаем её
            transform.Find("Main Camera").gameObject.SetActive(false);
            //отключаем скрипт PlayerController
            transform.Find("Canvas").gameObject.SetActive(false);
            this.enabled = false;
        }
        textUpdate = GetComponent<TextUpdate>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveHorizontal = Input.GetAxis("Horizontal");
        float moveVertical = Input.GetAxis("Vertical");
        direction = new Vector3(moveHorizontal, 0.0f, moveVertical);
        direction = transform.TransformDirection(direction);
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(new Vector3(0, jumpForce, 0), ForceMode.Impulse);
            isGrounded = false;
            characterSounds.Stop();
            AudioSource.PlayClipAtPoint(jump, transform.position);
            anim.SetBool("Jump", true);
        }
        if (Input.GetKey(KeyCode.LeftShift) && isGrounded)
        {
            movementSpeed = shiftSpeed; 
        }
        else
        {
            movementSpeed = noShift; 
        }

        if(direction.x != 0 || direction.z != 0)
        {
            anim.SetBool("Run", true);
            if(!characterSounds.isPlaying && isGrounded)
            {
                characterSounds.Play();
            }
        }
        
        if(direction.x == 0 && direction.z == 0)
        {
            anim.SetBool("Run", false);
            characterSounds.Stop();
        }

        if(Input.GetKeyDown(KeyCode.Alpha1) && isPistol)
        {
            ChooseWeapon(Weapons.Pistol);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.Pistol);
        }

        if (Input.GetKeyDown(KeyCode.Alpha2) && isRifle)
        {
            ChooseWeapon(Weapons.Rifle);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.Rifle);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3) && isMiniGun)
        {
            ChooseWeapon(Weapons.MiniGun);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.MiniGun);
        }

        if (Input.GetKeyDown(KeyCode.Alpha5) && isNoWeapon)
        {
            ChooseWeapon(Weapons.None);
            photonView.RPC("ChooseWeapon", RpcTarget.All, Weapons.None);
        }
    }
    void FixedUpdate()
    {
        rb.MovePosition(transform.position + direction * currentSpeed * Time.deltaTime);
    }
    void OnCollisionEnter(Collision collision)
    {
        isGrounded = true;
        anim.SetBool("Jump", false);
    }


    
    
    [PunRPC]
    public void ChooseWeapon(Weapons weapons)
    {
        anim.SetBool("Pistol", weapons == Weapons.Pistol);

        anim.SetBool("Assault", weapons == Weapons.Rifle);

        anim.SetBool("MiniGun", weapons == Weapons.MiniGun);

        anim.SetBool("NoWeapon", weapons == Weapons.None);

        pistol.SetActive(weapons == Weapons.Pistol);

        rifle.SetActive(weapons == Weapons.Rifle);

        miniGun.SetActive(weapons == Weapons.MiniGun);

        if(weapons != Weapons.None)
        {
            cusror.enabled = true;
        }
        else
        {
            cusror.enabled = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        switch (other.gameObject.tag)
            {
                case "pistol":
                    if (!isPistol)
                    {
                        isPistol = true;
                        pistolUI.color = Color.white;
                        ChooseWeapon(Weapons.Pistol);
                    }
                    break;
                case "rifle":
                    if (!isRifle)
                    {
                        isRifle = true;
                        rifleUI.color = Color.white;
                        ChooseWeapon(Weapons.Rifle);
                    }
                    break;
                case "minigun":
                    if (!isMiniGun)
                    {
                        isMiniGun = true;
                        miniGunUI.color = Color.white;
                        ChooseWeapon(Weapons.MiniGun);
                    }
                    break;
                default:
                    break;
        }
            Destroy(other.gameObject);
    }
    public void GetDamage(int count)
    {
        photonView.RPC("ChangeHealth", RpcTarget.All, count);
    }
    [PunRPC]
    public void ChangeHealth(int count)
    {
        health -= count;
        textUpdate.SetHealth(health);
        damageUi.SetActive(true);
        Invoke("RemoveDamageUi", 0.1f);
        if (health <= 0) 
        {
            anim.SetBool("Die", true);
            transform.Find("Main Camera").GetComponent<ThirdPersonCamera>().isSpectator = true;
            ChooseWeapon(Weapons.None);
            this.enabled = false;
            gameManager.ChangePlayersList();
        }
    } 
    void RemoveDamageUi()
    {
        damageUi.SetActive(false);
    }   
}