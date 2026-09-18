using UnityEngine;

public class CameraMover : MonoBehaviour
{
    public Transform[] Levels;
    Transform dest;
    static public CameraMover Instance;

    void Awake()
    {
        Instance = this;
        dest = transform; 
    }
    void Update()
    {
        transform.position = Vector3.Lerp(transform.position, dest.position, Time.deltaTime * 5f);
        transform.position += Vector3.back * 10;
    }

    #region API
    public void SetLevel(int lvl)
    {
        if (lvl >= Levels.Length && lvl < 0)
        {
            return;
        }
        dest = Levels[lvl];
    
    }
    #endregion
}
