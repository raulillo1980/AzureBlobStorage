using Azure.Storage;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.Threading.Tasks;

public class Program
{
    private const string blobServiceEndpoint = "https://swtstgrgcdevwe012.blob.core.windows.net/";
    private const string storageAccountName = "swtstgrgcdevwe012";
    private const string storageAccountKey = "wwlqyShG6tNZ+bBQB4ucdAyxGscYSSN8yHAytpVHZC1VkHg/UgBYPuFc50XIeYIr5MIPZ+8OcCdO+ASta0HXXA==";



    public static async Task Main(string[] args)
    {
            BlobServiceClient serviceClient= new BlobServiceClient(
                new Uri(blobServiceEndpoint),
                new StorageSharedKeyCredential(storageAccountName, storageAccountKey));

            AccountInfo accountInfo = await serviceClient.GetAccountInfoAsync();
            Console.WriteLine("Account Kind: " + accountInfo.AccountKind);
            Console.WriteLine("SKU Name: " + accountInfo.SkuName);  
            

            await foreach (BlobContainerItem container in serviceClient.GetBlobContainersAsync())
            {
                Console.WriteLine("Container Name: " + container.Name);
                Console.WriteLine("Container Last Modified: " + container.Properties.LastModified);
                BlobContainerClient containerClient= serviceClient.GetBlobContainerClient(container.Name);
                await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
                {
                    Console.WriteLine("\t Blob Name: " + blobItem.Name);
                    Console.WriteLine("\t Blob Last Modified: " + blobItem.Properties.LastModified);
                    
                }


        }

            string nuevocontenedor2024 = "nuevocontenedor2024";
            BlobContainerClient contenedor =serviceClient.GetBlobContainerClient(nuevocontenedor2024);
            contenedor.CreateIfNotExists();
            Console.WriteLine(contenedor.Uri.ToString());
            

            
    }
}

