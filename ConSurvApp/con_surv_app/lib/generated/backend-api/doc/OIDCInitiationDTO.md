# openapi.model.OIDCInitiationDTO

## Load the model package
```dart
import 'package:openapi/api.dart';
```

## Properties
Name | Type | Description | Notes
------------ | ------------- | ------------- | -------------
**authorizationUrl** | **String** | The full URL to redirect the user's browser to at the OIDC provider. | [optional] 
**state** | **String** | The OIDC state value. The frontend must store this and verify it matches what comes back in the callback query parameter before calling ExchangeOIDCCode. | [optional] 

[[Back to Model list]](../README.md#documentation-for-models) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to README]](../README.md)


