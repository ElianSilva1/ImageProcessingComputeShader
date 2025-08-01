using UnityEngine;
using UnityEngine.UI;

public class ImageProcessor : MonoBehaviour
{
    public ComputeShader computeShader;
    public RawImage display;
    public Texture sourceImage;
    
    private RenderTexture resultTexture;
    private string currentFilter = "None";
    
    void Start()
    {
        CreateRenderTexture();
        display.texture = sourceImage;
    }
    
    void CreateRenderTexture()
    {
        if (resultTexture != null)
            resultTexture.Release();
            
        resultTexture = new RenderTexture(sourceImage.width, sourceImage.height, 24);
        resultTexture.enableRandomWrite = true;
        resultTexture.Create();
    }
    
    public void SetFilter(string filterName)
    {
        // Se clicarmos no mesmo filtro que já está ativo, desativamos
        if (filterName == currentFilter)
        {
            display.texture = sourceImage;
            currentFilter = "None";
            Debug.Log("Filtro desativado");
            return;
        }
        
        // Caso contrário, aplicamos o novo filtro
        currentFilter = filterName;
        Debug.Log($"Aplicando filtro: {currentFilter}");
        ApplyFilter();
    }
    
    private void ApplyFilter()
    {
        if (currentFilter == "None")
        {
            display.texture = sourceImage;
            return;
        }
        
        int kernelHandle = computeShader.FindKernel(currentFilter);
        
        if (kernelHandle < 0)
        {
            Debug.LogError($"Kernel '{currentFilter}' not found!");
            return;
        }
        
        computeShader.SetTexture(kernelHandle, "SourceImage", sourceImage);
        computeShader.SetTexture(kernelHandle, "Result", resultTexture);
        computeShader.SetVector("TextureSize", new Vector2(sourceImage.width, sourceImage.height));
        
        // Configurações específicas para cada filtro
        switch (currentFilter)
        {
            case "Blur":
                computeShader.SetFloat("BlurRadius", 5f);
                break;
            case "Edge":
                computeShader.SetFloat("EdgeThreshold", 0.2f);
                break;
        }
        
        computeShader.Dispatch(
            kernelHandle, 
            Mathf.CeilToInt(sourceImage.width / 8f), 
            Mathf.CeilToInt(sourceImage.height / 8f), 
            1
        );
        
        display.texture = resultTexture;
    }
    
    void OnDestroy()
    {
        if (resultTexture != null)
            resultTexture.Release();
    }
}