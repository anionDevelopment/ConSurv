# openapi.model.OIDCCallbackRequestDTO

## Load the model package
```dart
import 'package:openapi/api.dart';
```

## Properties
Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**providerId** | **String** | The provider id that initiated the flow (e.g. \"keycloak-1\"). | [optional] 
**code** | **String** | The authorization code received from the OIDC provider callback. | [optional] 
**state** | **String** | The state value from the callback, used to look up the stored code verifier. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


