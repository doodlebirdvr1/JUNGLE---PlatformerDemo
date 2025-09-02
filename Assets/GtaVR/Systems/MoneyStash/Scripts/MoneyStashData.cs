using UnityEngine;

[CreateAssetMenu(fileName = "New MoneyStashData", menuName = "Money Stash Data")]
public class MoneyStashData : ScriptableObject
{
   public MoneyPickupItem moneyPrefab;
   public int minMoneyValue = 10;
   public int maxMoneyValue = 50;
   public int nbMoneyToSpawn = 3;
   
   public int GetRandomMoneyValue()
   {
       return Random.Range(minMoneyValue, maxMoneyValue);
   }
}
