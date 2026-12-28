#if UNITY_EDITOR
using Appcharge.PaymentLinks.Config;
using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(AppchargeConfig))]
public class AppchargeConfigEditor : Editor
{
    // Publisher Info
    SerializedProperty environment;
    SerializedProperty checkoutPublicKey;
    SerializedProperty browserMode;
    
    // Auto Integration
    SerializedProperty enableIntegrationOptions;
    
    // iOS Integration Settings
    SerializedProperty portraitOrientationLock;
    SerializedProperty enableHalfScreen;
    SerializedProperty enableIOSEntitlementsIntegration;
    SerializedProperty enableIOSURLSchemeIntegration;
    SerializedProperty enableIOSFrameworkIntegration;
    SerializedProperty associatedDomain;
    
    // iOS Entitlements Integration Exclusions
    SerializedProperty excludeCreateEntitlementsFile;
    SerializedProperty excludeCreateAssociatedDomainsKey;
    SerializedProperty excludeAddAssociatedDomain;
    
    // iOS URL Scheme Integration Exclusions
    SerializedProperty excludeSetURLSchemeTypeRole;
    SerializedProperty excludeSetURLSchemeName;
    SerializedProperty excludeAddURLScheme;
    
    // iOS Framework Integration Exclusions
    SerializedProperty excludeSetSwiftStandardLibrariesForFramework;
    SerializedProperty excludeSetLDRunpathSearchPaths;
    SerializedProperty excludeSetSwiftVersion;
    SerializedProperty excludeSetSwiftStandardLibrariesForMain;
    SerializedProperty excludeSetCodeSignEntitlements;
    SerializedProperty excludeSetCodeSignStyle;
    SerializedProperty excludeAddXCFramework;

    // Android Integration Settings
    SerializedProperty excludeAndroidX;
    SerializedProperty excludeJetifier;
    SerializedProperty excludeCoreKtx;
    SerializedProperty excludeActivityKtx;
    SerializedProperty excludeAndroidBrowserHelper;
    SerializedProperty excludeAndroidXBrowser;
    SerializedProperty excludeKotlinSerializationJson;
    SerializedProperty excludeKotlinCoroutinesCore;
    SerializedProperty excludeInternetPermission;
    SerializedProperty excludeQueriesBlock;
    SerializedProperty excludeAppchargeActivity;
    SerializedProperty excludeAppchargeActivityIntentFilters;
    SerializedProperty excludeExportedAttribute;
    SerializedProperty excludeCustomScheme;
    SerializedProperty excludeCustomHost;
    SerializedProperty excludeDiscouragedApiTool;
    SerializedProperty excludeCheckoutService;
    
    // Debug Mode
    SerializedProperty enableDebugMode;

    // Thread Dispatcher
    SerializedProperty enableMainThreadDispatcher;

    void OnEnable()
    {
        // Publisher Info
        environment = serializedObject.FindProperty("Environment");
        checkoutPublicKey = serializedObject.FindProperty("CheckoutPublicKey");
        
        // Auto Integration
        enableIntegrationOptions = serializedObject.FindProperty("EnableIntegrationOptions");
        browserMode = serializedObject.FindProperty("BrowserMode");
        portraitOrientationLock = serializedObject.FindProperty("PortraitOrientationLock");
        enableHalfScreen = serializedObject.FindProperty("EnableHalfScreen");

        // iOS Integration Settings
        enableIntegrationOptions = serializedObject.FindProperty("EnableIntegrationOptions");
        enableIOSEntitlementsIntegration = serializedObject.FindProperty("EnableIOSEntitlementsIntegration");
        enableIOSURLSchemeIntegration = serializedObject.FindProperty("EnableIOSURLSchemeIntegration");
        enableIOSFrameworkIntegration = serializedObject.FindProperty("EnableIOSFrameworkIntegration");
        associatedDomain = serializedObject.FindProperty("AssociatedDomain");
        
        // iOS Entitlements Integration Exclusions
        excludeCreateEntitlementsFile = serializedObject.FindProperty("ExcludeCreateEntitlementsFile");
        excludeCreateAssociatedDomainsKey = serializedObject.FindProperty("ExcludeCreateAssociatedDomainsKey");
        excludeAddAssociatedDomain = serializedObject.FindProperty("ExcludeAddAssociatedDomain");
        
        // iOS URL Scheme Integration Exclusions
        excludeSetURLSchemeTypeRole = serializedObject.FindProperty("ExcludeSetURLSchemeTypeRole");
        excludeSetURLSchemeName = serializedObject.FindProperty("ExcludeSetURLSchemeName");
        excludeAddURLScheme = serializedObject.FindProperty("ExcludeAddURLScheme");
        
        // iOS Framework Integration Exclusions
        excludeSetSwiftStandardLibrariesForFramework = serializedObject.FindProperty("ExcludeSetSwiftStandardLibrariesForFramework");
        excludeSetLDRunpathSearchPaths = serializedObject.FindProperty("ExcludeSetLDRunpathSearchPaths");
        excludeSetSwiftVersion = serializedObject.FindProperty("ExcludeSetSwiftVersion");
        excludeSetSwiftStandardLibrariesForMain = serializedObject.FindProperty("ExcludeSetSwiftStandardLibrariesForMain");
        excludeSetCodeSignEntitlements = serializedObject.FindProperty("ExcludeSetCodeSignEntitlements");
        excludeSetCodeSignStyle = serializedObject.FindProperty("ExcludeSetCodeSignStyle");
        excludeAddXCFramework = serializedObject.FindProperty("ExcludeAddXCFramework");

        // Android Integration Settings
        excludeAndroidX = serializedObject.FindProperty("ExcludeAndroidX");
        excludeJetifier = serializedObject.FindProperty("ExcludeJetifier");
        excludeCoreKtx = serializedObject.FindProperty("ExcludeCoreKtx");
        excludeActivityKtx = serializedObject.FindProperty("ExcludeActivityKtx");
        excludeAndroidBrowserHelper = serializedObject.FindProperty("ExcludeAndroidBrowserHelper");
        excludeAndroidXBrowser = serializedObject.FindProperty("ExcludeAndroidXBrowser");
        excludeKotlinSerializationJson = serializedObject.FindProperty("ExcludeKotlinSerializationJson");
        excludeKotlinCoroutinesCore = serializedObject.FindProperty("ExcludeKotlinCoroutinesCore");
        excludeInternetPermission = serializedObject.FindProperty("ExcludeInternetPermission");
        excludeQueriesBlock = serializedObject.FindProperty("ExcludeQueriesBlock");
        excludeAppchargeActivity = serializedObject.FindProperty("ExcludeAppchargeActivity");
        excludeAppchargeActivityIntentFilters = serializedObject.FindProperty("ExcludeAppchargeActivityIntentFilters");
        excludeExportedAttribute = serializedObject.FindProperty("ExcludeExportedAttribute");
        excludeCustomScheme = serializedObject.FindProperty("ExcludeCustomScheme");
        excludeCustomHost = serializedObject.FindProperty("ExcludeCustomHost");
        excludeDiscouragedApiTool = serializedObject.FindProperty("ExcludeDiscouragedApiTool");
        excludeCheckoutService = serializedObject.FindProperty("ExcludeCheckoutService");
        
        // Debug Mode
        enableDebugMode = serializedObject.FindProperty("EnableDebugMode");

        // Thread Dispatcher
        enableMainThreadDispatcher = serializedObject.FindProperty("EnableMainThreadDispatcher");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        bool isWebGL = EditorUserBuildSettings.activeBuildTarget == BuildTarget.WebGL;

        if (isWebGL)
        {
            EditorGUILayout.LabelField("Publisher Info", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(environment);
            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Configuration Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(enableMainThreadDispatcher);
            EditorGUILayout.PropertyField(enableDebugMode);
            serializedObject.ApplyModifiedProperties();
            return;
        }

        bool isIOS = EditorUserBuildSettings.activeBuildTarget == BuildTarget.iOS;
        bool isAndroid = EditorUserBuildSettings.activeBuildTarget == BuildTarget.Android;

        EditorGUILayout.LabelField("Publisher Info", EditorStyles.boldLabel);
        EditorGUILayout.PropertyField(environment);
        EditorGUILayout.PropertyField(checkoutPublicKey);
        EditorGUILayout.Space();

        if (isAndroid || isIOS) {
            EditorGUILayout.LabelField("Configuration Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(enableMainThreadDispatcher);
            EditorGUILayout.PropertyField(enableHalfScreen);
            EditorGUILayout.PropertyField(enableDebugMode);
            EditorGUILayout.PropertyField(browserMode);

            if (isIOS) {
                EditorGUILayout.PropertyField(associatedDomain);
                EditorGUILayout.PropertyField(portraitOrientationLock);
                EditorGUILayout.Space();
            }

            EditorGUILayout.LabelField("Integration Settings", EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(enableIntegrationOptions);

            if (enableIntegrationOptions.boolValue)
            {
                if (isIOS)
                {
                    EditorGUILayout.PropertyField(enableIOSFrameworkIntegration);
                    if (enableIOSFrameworkIntegration.boolValue)
                    {
                        EditorGUI.indentLevel++;
                        EditorGUILayout.PropertyField(excludeSetSwiftStandardLibrariesForFramework);
                        EditorGUILayout.PropertyField(excludeSetLDRunpathSearchPaths);
                        EditorGUILayout.PropertyField(excludeSetSwiftVersion);
                        EditorGUILayout.PropertyField(excludeSetSwiftStandardLibrariesForMain);
                        EditorGUILayout.PropertyField(excludeSetCodeSignEntitlements);
                        EditorGUILayout.PropertyField(excludeSetCodeSignStyle);
                        EditorGUILayout.PropertyField(excludeAddXCFramework);
                        EditorGUI.indentLevel--;
                    }
                    
                    EditorGUILayout.Space();
                    EditorGUILayout.PropertyField(enableIOSEntitlementsIntegration);
                    if (enableIOSEntitlementsIntegration.boolValue && associatedDomain.stringValue != "")
                    {
                        EditorGUI.indentLevel++;
                        EditorGUILayout.PropertyField(excludeCreateEntitlementsFile);
                        EditorGUILayout.PropertyField(excludeCreateAssociatedDomainsKey);
                        EditorGUILayout.PropertyField(excludeAddAssociatedDomain);
                        EditorGUI.indentLevel--;
                    }
                    
                    EditorGUILayout.Space();
                    EditorGUILayout.PropertyField(enableIOSURLSchemeIntegration, new GUIContent("Enable iOS URL Scheme Integration"));
                    if (enableIOSURLSchemeIntegration.boolValue)
                    {
                        EditorGUI.indentLevel++;
                        EditorGUILayout.PropertyField(excludeSetURLSchemeTypeRole);
                        EditorGUILayout.PropertyField(excludeSetURLSchemeName);
                        EditorGUILayout.PropertyField(excludeAddURLScheme);
                        EditorGUI.indentLevel--;
                    }
                }

                if (isAndroid)
                {
                    EditorGUILayout.PropertyField(excludeAndroidX);
                    EditorGUILayout.PropertyField(excludeJetifier);
                    EditorGUILayout.PropertyField(excludeCoreKtx);
                    EditorGUILayout.PropertyField(excludeActivityKtx);
                    EditorGUILayout.PropertyField(excludeAndroidBrowserHelper);
                    EditorGUILayout.PropertyField(excludeAndroidXBrowser);
                    EditorGUILayout.PropertyField(excludeKotlinSerializationJson);
                    EditorGUILayout.PropertyField(excludeKotlinCoroutinesCore);

                    EditorGUILayout.PropertyField(excludeInternetPermission);
                    EditorGUILayout.PropertyField(excludeQueriesBlock);
                    EditorGUILayout.PropertyField(excludeCheckoutService);
                    EditorGUILayout.PropertyField(excludeAppchargeActivity);
                    
                    if (!excludeAppchargeActivity.boolValue)
                    {
                        EditorGUI.indentLevel++;
                        EditorGUILayout.PropertyField(excludeExportedAttribute);
                        EditorGUILayout.PropertyField(excludeDiscouragedApiTool);
                        EditorGUILayout.PropertyField(excludeAppchargeActivityIntentFilters);
                        EditorGUILayout.PropertyField(excludeCustomScheme);
                        EditorGUILayout.PropertyField(excludeCustomHost);
                        EditorGUI.indentLevel--;
                    }
                }
            }
        }

        serializedObject.ApplyModifiedProperties();
    }

}
#endif