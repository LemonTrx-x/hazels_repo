using UnityEngine;
using System.IO;
using System.Collections;
using System.Security.Cryptography;
using System.Text;

/// <summary>
/// 
/// Taken from a tutorial on YouTube
/// 
/// </summary>

public static class SaveSystem
{
    //Just to have samples here
    //Save Game: StartCoroutine(SaveSystem.SaveGame(data, 1)); //Slot 1
    //Load Game: StartCoroutine(SaveSystem.LoadGame(data, slot));
    
    //Rutas de guardado
    public static readonly string savePathSlot1 = Application.persistentDataPath + "/game_01.save";
    public static readonly string savePathSlot2 = Application.persistentDataPath + "/game_02.save";
    public static readonly string savePathSlot3 = Application.persistentDataPath + "/game_03.save";

    //Clave de Encriptado AES (debe ser de 16, 24 o 32 caracteres)
    private static readonly byte[] aesKey = Encoding.UTF8.GetBytes("LlaveSupetSecret");
    private static readonly byte[] aesIV = Encoding.UTF8.GetBytes("LlaveSupetSecret");

    //Guardar Partida
    public static IEnumerator SaveGame(SaveData data, int slot)
    {
        //Convertir SaveData a JSON
        string json_data = JsonUtility.ToJson(data);

        //Encriptar los datos con AES
        byte[] encryptedData = EncryptStringToBytes_AES(json_data);

        switch (slot)
        {
            case 1:
                //Guardar los datos en un archivo binario en el slot 1
                File.WriteAllBytes(savePathSlot1, encryptedData);
                //PlayerPrefs fecha de guardado
                PlayerPrefs.SetString("slotDate1", System.DateTime.Now.ToString());
                break;
            case 2:
                //Guardar los datos en un archivo binario en el slot 2
                File.WriteAllBytes(savePathSlot2, encryptedData);
                //PlayerPrefs fecha de guardado
                PlayerPrefs.SetString("slotDate2", System.DateTime.Now.ToString());
                break;
            case 3:
                //Guardar los datos en un archivo binario en el slot 3
                File.WriteAllBytes(savePathSlot3, encryptedData);
                //PlayerPrefs fecha de guardado
                PlayerPrefs.SetString("slotDate1", System.DateTime.Now.ToString());
                break;
        }

        Debug.Log("Saved data.");
        yield return null;
    }

    //Cargar Partida
    public static IEnumerator LoadGame(SaveData data, int slot)
    {
        byte[] encryptedData;

        switch (slot)
        {
            case 1:
                //Cargar datos encriptados del archivo binario
                encryptedData = File.ReadAllBytes(savePathSlot1);
                break;
            case 2:
                //Cargar datos encriptados del archivo binario
                encryptedData = File.ReadAllBytes(savePathSlot2);
                break;
            case 3:
                //Cargar datos encriptados del archivo binario
                encryptedData = File.ReadAllBytes(savePathSlot3);
                break;
            default:
                Debug.LogError("Not valid slot.");
                yield break;
        }

        if (encryptedData != null)
        {
            //Desencriptar los datos con AES
            string decryptedData = DesencryptStringFromBytes_Aes(encryptedData);

            //Convertir JSON a SaveData
            JsonUtility.FromJsonOverwrite(decryptedData, data);

            Debug.Log("Data loaded.");
        }

        yield return null;
    }

    //Encriptar una cadena de texto utilizando AES
    private static byte[] EncryptStringToBytes_AES(string plainText)
    {
        byte[] encrypted;

        //Crea un objeto AES con la clave y el IV especificados
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = aesKey;
            aesAlg.IV = aesIV;

            //Crea un encriptador para realizar la transformación de la secuencia
            ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV);

            //Crea el flujo de memoria para la transformación
            using (MemoryStream msEncrypt = new MemoryStream())
            {
                //Crea el flujo de cifrado para escribir los datos cifrados de él
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        //Escribe todos los datos en el flujo
                        swEncrypt.Write(plainText);
                    }

                    encrypted = msEncrypt.ToArray();
                }
            }

            //Retorna los datos encriptados
            return encrypted;
        }
    }

    //Desencriptar datos utilizando AES
    private static string DesencryptStringFromBytes_Aes(byte[] cipherText)
    {
        string plaintext = null;

        //Crea un objeto AES con la clave y el IV especificos
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = aesKey;
            aesAlg.IV = aesIV;

            //Crea un desencriptador para realizar la transformación inversa de la secuencia
            ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV);

            //Crea el flujo de memoria para la transformación
            using (MemoryStream msDecrypt = new MemoryStream(cipherText))
            {
                //Crea el flujo de cifrado para leer los datos cifrados de él
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        //Lee los datos desencriptados desde el flujo y los color en una cadena
                        plaintext = srDecrypt.ReadToEnd();
                    }
                }
            }

            //Retorna los datos desencriptados
            return plaintext;
        }
    }
}
