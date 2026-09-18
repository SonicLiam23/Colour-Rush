using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    static bool playerExists;
    static public Player Instance;
    public Transform start;
    public GameObject[] colours;
    int ind = 0;

    public GameObject lastBlock;
    public Stack<GameObject> blocks;

    public Rigidbody2D rb;
    public PlayerInput Input;

    public SpriteRenderer[] eyes;

    private void Awake()
    {
        if (!playerExists)
        {
            playerExists = true;
            Instance = this;
            rb = GetComponent<Rigidbody2D>();
            blocks = new();
            Input = GetComponent<PlayerInput>();
        }
        else
        {
            Destroy(GetComponent<Rigidbody2D>());
            Destroy(GetComponent<PlayerInput>());
            Destroy(GetComponent<Player>());
        }
    }

    #region API
    public void Loop()
    {
        lastBlock = Instantiate(colours[ind], transform.position, transform.rotation);
        lastBlock.transform.localScale = transform.localScale;
        blocks.Push(lastBlock);
        transform.position = start.position;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 1f;
        
    }

    public void Bounce(float force)
    {
        Vector2 tempVel = rb.linearVelocity;
        tempVel.y = force * rb.gravityScale;
        rb.linearVelocity = tempVel;
    }

    public void ChangeColour(int dir)
    {
        ind += dir;
        if (ind >= colours.Length)
        {
            ind = 0;
        }
        else if (ind < 0)
        {
            ind = colours.Length - 1;
        }
        Debug.Log(ind);
        Color c = colours[ind].GetComponent<SpriteRenderer>().color;
        foreach (SpriteRenderer eye in eyes)
        {
            eye.color = c; 
        }
    }
    public void DeleteLast()
    {
        if (lastBlock != null)
        {
            Destroy(lastBlock);
            lastBlock = null;
            blocks.Pop();
        }
    }

    public void DeleteAll()
    {
        lastBlock = null;
        foreach (GameObject b in blocks)
        {
            Destroy(b);
            blocks.Pop();
        }
    }

    public void Reset(Transform resetpos)
    {
        DeleteAll();
        Instance.transform.position = resetpos.position;

    }
    #endregion
}