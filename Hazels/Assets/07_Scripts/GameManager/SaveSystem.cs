using UnityEngine;
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

public static class SaveSystem
{
    public const int MaxSlots = 3;

    //Clave de Encriptado AES (16, 24 o 32 bytes) e IV (16 bytes)
    private static readonly byte[] aesKey = Encoding.UTF8.GetBytes("LlaveSupetSecret");
    private static readonly byte[] aesIV  = Encoding.UTF8.GetBytes("LlaveSupetSecret");

    public static string GetSavePath(int slot) => Path.Combine(Application.persistentDataPath, $"game_{slot:00}.save");

    public static bool IsValidSlot(int slot) => slot >= 1 && slot <= MaxSlots;

    //True solo si el slot es válido y el archivo existe de verdad
    public static bool SlotExists(int slot) => IsValidSlot(slot) && File.Exists(GetSavePath(slot));

    //Guardar Partida
    public static bool SaveGame(SaveData data, int slot)
    {
        if (!IsValidSlot(slot)) { Debug.LogError("Not valid slot: " + slot); return false; }

        try
        {
            string path = GetSavePath(slot);
            byte[] encryptedData = EncryptStringToBytes_AES(JsonUtility.ToJson(data));
            File.WriteAllBytes(path, encryptedData);

            PlayerPrefs.SetString("slotDate" + slot, DateTime.Now.ToString());
            PlayerPrefs.Save();

            Debug.Log("Saved data in: " + path);
            return true;
        }
        
        catch (Exception e)
        {
            Debug.LogError("Error saving slot " + slot + ": " + e);
            return false;
        }
    }

    //Cargar Partida. Devuelve false si el slot está vacío o el archivo está corrupto
    public static bool LoadGame(SaveData data, int slot)
    {
        if (!SlotExists(slot))
        {
            Debug.Log("Slot " + slot + " is empty.");
            return false;
        }

        try
        {
            byte[] encryptedData = File.ReadAllBytes(GetSavePath(slot));
            string json = DecryptStringFromBytes_AES(encryptedData);
            JsonUtility.FromJsonOverwrite(json, data);

            Debug.Log("Data loaded from slot " + slot);
            return true;
        }

        catch (Exception e)
        {
            Debug.LogError("Error loading slot " + slot + ": " + e);
            return false;
        }
    }

    private static byte[] EncryptStringToBytes_AES(string plainText)
    {
        using (Aes aes = Aes.Create())
        using (ICryptoTransform encryptor = aes.CreateEncryptor(aesKey, aesIV))
        using (MemoryStream ms = new MemoryStream())
        {
            using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (StreamWriter sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }
            
            return ms.ToArray();
        }
    }

    private static string DecryptStringFromBytes_AES(byte[] cipherText)
    {
        using (Aes aes = Aes.Create())
        using (ICryptoTransform decryptor = aes.CreateDecryptor(aesKey, aesIV))
        using (MemoryStream ms = new MemoryStream(cipherText))
        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
        using (StreamReader sr = new StreamReader(cs))
        {
            return sr.ReadToEnd();
        }
    }
}