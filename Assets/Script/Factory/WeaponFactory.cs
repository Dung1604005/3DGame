using UnityEngine;

public class WeaponFactory
{
    public static T CreateWeapon<T>() where T: class, IWeapon, new()
    {
        T newWeapon = new T();
        return newWeapon;

        
        
    }
}


public interface IWeapon
{
    public void Attack();
}