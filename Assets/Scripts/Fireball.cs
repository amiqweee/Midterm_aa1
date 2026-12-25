using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Launch(float direction)
    {
        GetComponent<Rigidbody2D>().linearVelocity = new Vector2(direction * speed, 0);
        Destroy(gameObject, 5f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent(out HeroPlayer hero))
        {
            hero.HitState();
            Destroy(gameObject);
        }
    }
}
