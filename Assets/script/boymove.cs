using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class boymove : MonoBehaviour
{
    private Rigidbody2D reg;
    int speed = 40;
    int jump = 60;
    public GameObject BG_0;
    public GameObject p1_0;
    public GameObject p2_0;
    public GameObject wall;
    public GameObject maincamira;
    public AudioSource S1;

    void Start()
    {

    }

    void Update()
    {
        reg = GetComponent<Rigidbody2D>();

        int x = 0;
        int y = 0;

        if (Input.GetKey("right"))
        {
            x = speed;
            transform.localScale = new Vector3(3, 3, 1);
            BG_0.transform.position += Vector3.left * speed * Time.deltaTime;
            p1_0.transform.position += Vector3.left * speed * Time.deltaTime;
            p2_0.transform.position += Vector3.left * speed * Time.deltaTime;
            wall.transform.position += Vector3.left * speed * Time.deltaTime;
            maincamira.transform.position += Vector3.left * speed * Time.deltaTime;
        }
        else if (Input.GetKey("left"))
        {
            x = -speed;
            transform.localScale = new Vector3(-3, 3, 1);
            BG_0.transform.position += Vector3.right * speed * Time.deltaTime;
            p1_0.transform.position += Vector3.right * speed * Time.deltaTime; 
            p2_0.transform.position += Vector3.right * speed * Time.deltaTime;
            wall.transform.position += Vector3.right * speed * Time.deltaTime;
            maincamira.transform.position += Vector3.right * speed * Time.deltaTime;
        }
        else if (Input.GetKey("up"))
        {
            y = jump;
        }
        else
        {
            y = -jump;
        }

        reg.AddForce(new Vector2(x, y));
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "target")
        {
            Destroy(collision.gameObject);
            coinscore.scorevalue += 10;
            S1.Play();
        }
        else if (collision.gameObject.tag == "zombi")
        {
            coinscore.scorevalue -= 10;
            Destroy(collision.gameObject);

        }
        else if (collision.gameObject.tag == "door")
        {
            Application.LoadLevel("winnerscene");
        }
    }
}

