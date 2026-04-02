using UnityEngine;

public class PersistentMusic : MonoBehaviour
{
    private static PersistentMusic instance;

    void Awake()
    {
        // If an instance already exists and it's NOT this one
        if (instance != null && instance != this)
        {
            // then this is a duplicate created by restarting, destroy it
            Destroy(this.gameObject);
            return;
        }

        // If no instance exists this object becomes the main object
        instance = this;

        // Keep alive into game over
        DontDestroyOnLoad(this.gameObject);
    }
}