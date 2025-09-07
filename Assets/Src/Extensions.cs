using UnityEngine;

namespace Test2
{
    public static class Extensions
    {
        public static T GetInParent<T>(this MonoBehaviour self)
        {
            Transform current = self.transform;
    
            while (current != null)
            {
                T component = current.GetComponent<T>();
                if (component != null)
                    return component;
        
                current = current.parent;
            }
            
            return default;
        }
    }
}