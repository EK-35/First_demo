using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 14f;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");

        transform.Translate(new Vector3(x, y, 0) * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();

            if (sr.color == Color.white)
                sr.color = Color.red;
            else
                sr.color = Color.white;
        }
    }
}