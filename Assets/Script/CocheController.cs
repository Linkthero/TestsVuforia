using UnityEngine;

public class CocheController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Up()
    {
        transform.Translate(Vector3.forward * Time.deltaTime * 3);
    }
    public void Down()
    {
        transform.Translate(Vector3.back * Time.deltaTime * 3);
    }
    public void Left()
    {
        transform.Translate(Vector3.left * Time.deltaTime * 3);
    }
    public void Right()
    {
        transform.Translate(Vector3.right * Time.deltaTime * 3);
    }


}
