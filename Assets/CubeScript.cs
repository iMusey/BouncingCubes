using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CubeScript : MonoBehaviour
{
    public float hpMax;
    public float hp;
    public float strength;
    public float speed;
    public float size;

    public float maxIFs;
    public float iFrames;
    public GameObject hurt;

    public float heal;
    public GameObject healed;

    public Vector3 direction;

    public Rigidbody rb;
    public MeshRenderer mRend;
    public Material mat;

    // Start is called before the first frame update
    void Start()
    {
        direction = new Vector3((Random.Range(-1, 2)), (Random.Range(-1, 2)), (Random.Range(-1, 2)));
        if (direction.magnitude == 0)
        {
            direction = new Vector3(0,1,1);
        }
        rb.velocity = direction.normalized * speed;

        ChangeMat();
    }

    // Update is called once per frame
    void Update()
    {
        // move in target direction
        direction = rb.velocity.normalized;
        if (direction.magnitude == 0)
        {
            direction = new Vector3((Random.Range(-1, 2)), (Random.Range(-1, 2)), (Random.Range(-1, 2)));
        }
        rb.velocity = direction * speed * (2 - hp / hpMax) * GameManager.instance.timeScaleFactor;

        // when out of hp, DIE!!!!!
        if (hp <= 0)
        {
            Destroy(gameObject);
        }

        // iframes
        if (iFrames >= 0)
        {
            iFrames -= Time.deltaTime;
            hurt.SetActive(true);
        }
        else
        {
            hurt.SetActive(false);
        }

        // healing effect
        if (heal >= 0)
        {
            heal -= Time.deltaTime;
            healed.SetActive(true);
        }
        else
        {
            healed.SetActive(false);
        }

        // shrink when low
        transform.localScale = Vector3.one * (size * ((hp / hpMax) * 0.85f + 0.15f));

    }

    public void ChangeMat()
    {
        mRend.material = mat;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<CubeScript>() != null)
        {
            CubeScript target = collision.gameObject.GetComponent<CubeScript>();
            if (target.iFrames <= 0)
            {
                target.hp -= strength;
                target.iFrames = target.maxIFs;
            }
        }

        if (Random.value > 0.75)
        {
            direction = new Vector3((Random.Range(-1f, 1)), (Random.Range(-1f, 1)), (Random.Range(-1f, 1)));
            rb.velocity = direction.normalized * speed * (2 - hp/hpMax) * GameManager.instance.timeScaleFactor;
        }
    }
}
