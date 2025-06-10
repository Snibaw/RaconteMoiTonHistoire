using UnityEngine;

public class CustomRainbowMaterial : ReusableMaterial
{
    [SerializeField]
    private bool random = false;
    [ SerializeField ][ Range( -180f, 180f ) ]
    private float hueOffset = 0f;
    [SerializeField]
    private float hueSpeed = 1f;
    
    private float _hueValue;
    private static readonly int _hueOffset = Shader.PropertyToID( "_HueOffset" );

    protected override void Start()
    {
        base.Start();
        if (instantiatedMaterial == null) 
        {
            Debug.LogError("Instantiated material is null. Ensure the base Start method is called correctly.");
            return;
        }
        
        float startHue = random ? Random.Range(-180f, 180f) : hueOffset;
        instantiatedMaterial.SetFloat(_hueOffset, startHue);
        _hueValue = startHue;
    }

    private void Update()
    {
        _hueValue += hueSpeed * Time.deltaTime;
        instantiatedMaterial.SetFloat(_hueOffset, _hueValue);
    }
}
