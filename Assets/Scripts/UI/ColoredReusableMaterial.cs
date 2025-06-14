using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class ColoredReusableMaterial : ReusableMaterial
{
    [SerializeField]
    private bool randomStartValue = false;
    [ SerializeField ][ Range( -180f, 180f ) ]
    private float hueStartValue = 0f;
    [SerializeField]
    private float hueSpeed = 0f;
    
    //Debug
    [Header("Debug")]
    [SerializeField] [ Range( -180f, 180f ) ] private float forcedHueValue = 0f;
    private float lastForcedHueValue = 0f;
            
    private float _hueValue;
    private static readonly int _hueProperty = Shader.PropertyToID( "_HueOffset" );

    public float HueValue
    {
        get => _hueValue;
        set
        {
            _hueValue = value;
            instantiatedMaterial.SetFloat(_hueProperty, _hueValue);
        }
    }
    
    protected override void Start()
    {
        base.Start();
        if (instantiatedMaterial == null) 
        {
            Debug.LogError("Instantiated material is null. Ensure the base Start method is called correctly.");
            return;
        }
        
        lastForcedHueValue = forcedHueValue;
        _hueValue = randomStartValue ? Random.Range(-180f, 180f) : hueStartValue;
        instantiatedMaterial.SetFloat(_hueProperty, _hueValue);
    }

    private void Update()
    {
        DebugUpdate();
        
        if(hueSpeed == 0f) return;
        _hueValue += hueSpeed * Time.deltaTime;
        instantiatedMaterial.SetFloat(_hueProperty, _hueValue);
    }

    private void DebugUpdate()
    {
        if( Math.Abs( forcedHueValue - lastForcedHueValue ) > 0.01 )
        {
            lastForcedHueValue = forcedHueValue;
            HueValue = forcedHueValue;
        }
    }
}