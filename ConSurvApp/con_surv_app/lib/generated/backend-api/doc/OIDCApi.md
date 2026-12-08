# openapi.api.OIDCApi

## Load the API package
```dart
import 'package:openapi/api.dart';
```

All URIs are relative to *http://localhost*

Method | HTTP request | Description
------------- | ------------- | -------------
[**aPIV3OIDCControllerExchangeOIDCCodePost**](OIDCApi.md#apiv3oidccontrollerexchangeoidccodepost) | **POST** /API/v3/OIDCController/ExchangeOIDCCode | Exchanges the OIDC authorization code for a ConSurv access token. Creates a new ConSurv account for the user on their first login via this provider.
[**aPIV3OIDCControllerGetOIDCProvidersGet**](OIDCApi.md#apiv3oidccontrollergetoidcprovidersget) | **GET** /API/v3/OIDCController/GetOIDCProviders | Returns the list of configured OIDC providers. An empty list means OIDC login is not available.
[**aPIV3OIDCControllerInitiateOIDCLoginGet**](OIDCApi.md#apiv3oidccontrollerinitiateoidcloginget) | **GET** /API/v3/OIDCController/InitiateOIDCLogin | Initiates an OIDC login for the specified provider. Returns the authorization URL to redirect the user to.


# **aPIV3OIDCControllerExchangeOIDCCodePost**
> AccessToken aPIV3OIDCControllerExchangeOIDCCodePost(oIDCCallbackRequestDTO)

Exchanges the OIDC authorization code for a ConSurv access token. Creates a new ConSurv account for the user on their first login via this provider.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = OIDCApi();
final oIDCCallbackRequestDTO = OIDCCallbackRequestDTO(); // OIDCCallbackRequestDTO | 

try {
    final result = api_instance.aPIV3OIDCControllerExchangeOIDCCodePost(oIDCCallbackRequestDTO);
    print(result);
} catch (e) {
    print('Exception when calling OIDCApi->aPIV3OIDCControllerExchangeOIDCCodePost: $e\n');
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **oIDCCallbackRequestDTO** | [**OIDCCallbackRequestDTO**](OIDCCallbackRequestDTO.md)|  | [optional] 

### Return type

[**AccessToken**](AccessToken.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: application/json, text/json, application/*+json
 - **Accept**: text/plain, application/json, text/json

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **aPIV3OIDCControllerGetOIDCProvidersGet**
> List<OIDCProviderDTO> aPIV3OIDCControllerGetOIDCProvidersGet()

Returns the list of configured OIDC providers. An empty list means OIDC login is not available.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = OIDCApi();

try {
    final result = api_instance.aPIV3OIDCControllerGetOIDCProvidersGet();
    print(result);
} catch (e) {
    print('Exception when calling OIDCApi->aPIV3OIDCControllerGetOIDCProvidersGet: $e\n');
}
```

### Parameters
This endpoint does not need any parameter.

### Return type

[**List<OIDCProviderDTO>**](OIDCProviderDTO.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/json, text/json

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **aPIV3OIDCControllerInitiateOIDCLoginGet**
> OIDCInitiationDTO aPIV3OIDCControllerInitiateOIDCLoginGet(providerId)

Initiates an OIDC login for the specified provider. Returns the authorization URL to redirect the user to.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = OIDCApi();
final providerId = providerId_example; // String | The id of the OIDC provider (e.g. \"keycloak-1\").

try {
    final result = api_instance.aPIV3OIDCControllerInitiateOIDCLoginGet(providerId);
    print(result);
} catch (e) {
    print('Exception when calling OIDCApi->aPIV3OIDCControllerInitiateOIDCLoginGet: $e\n');
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **providerId** | **String**| The id of the OIDC provider (e.g. \"keycloak-1\"). | [optional] 

### Return type

[**OIDCInitiationDTO**](OIDCInitiationDTO.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/json, text/json

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

