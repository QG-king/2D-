using UnityEngine;

//Generic Singleton Class
//Singletons are classes that can only have 1 object (or instance) at a time.
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour {
    private static T instance;

    public static T Instance    //using Capital I for Public
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<T>();
            }
            return instance;
        }
    }
}
