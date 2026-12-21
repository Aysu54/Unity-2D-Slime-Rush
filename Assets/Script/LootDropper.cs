using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class LootItem
{
    public GameObject itemPrefab; // Düşecek Power-Up Prefab'ı
    [Range(0, 100)]
    public float dropChance;      // Düşme ihtimali (%)
}

public class LootDropper : MonoBehaviour
{
    public List<LootItem> lootTable = new List<LootItem>();

    // Düşmanın canı 0 olduğunda (Destroy edilmeden hemen önce) bu metodu çağır
    public void DropLoot()
    {
        float randomValue = Random.Range(0f, 100f);
        List<LootItem> possibleItems = new List<LootItem>();

        // Şansı tutan eşyaları listeye ekle
        foreach (LootItem item in lootTable)
        {
            if (randomValue <= item.dropChance)
            {
                possibleItems.Add(item);
            }
        }

        // Eğer birden fazla eşya şansı tuttuysa aralarından rastgele birini seç
        if (possibleItems.Count > 0)
        {
            LootItem chosenItem = possibleItems[Random.Range(0, possibleItems.Count)];
            Instantiate(chosenItem.itemPrefab, transform.position, Quaternion.identity);
        }
    }
}