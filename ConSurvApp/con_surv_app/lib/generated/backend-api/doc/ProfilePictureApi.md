# openapi.api.ProfilePictureApi

## Load the API package
```dart
import 'package:openapi/api.dart';
```

All URIs are relative to *http://localhost*

Method | HTTP request | Description
------------- | ------------- | -------------
[**aPIV3ProfilePictureControllerGetProfilePictureGet**](ProfilePictureApi.md#apiv3profilepicturecontrollergetprofilepictureget) | **GET** /API/v3/ProfilePictureController/GetProfilePicture | Returns the profile-picture of the given user.
[**aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet**](ProfilePictureApi.md#apiv3profilepicturecontrollergetprofilepicturesfromgravatarareenabledget) | **GET** /API/v3/ProfilePictureController/GetProfilePicturesFromGravatarAreEnabled | Returns whether the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.
[**aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut**](ProfilePictureApi.md#apiv3profilepicturecontrollersetprofilepicturesfromgravatarareenabledput) | **PUT** /API/v3/ProfilePictureController/SetProfilePicturesFromGravatarAreEnabled | Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.


# **aPIV3ProfilePictureControllerGetProfilePictureGet**
> ProfilePictureDTO aPIV3ProfilePictureControllerGetProfilePictureGet(xAccessToken, userId)

Returns the profile-picture of the given user.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = ProfilePictureApi();
final xAccessToken = xAccessToken_example; // String | Access Token
final userId = userId_example; // String | The id of the user whose profile-picture is requested.

try {
    final result = api_instance.aPIV3ProfilePictureControllerGetProfilePictureGet(xAccessToken, userId);
    print(result);
} catch (e) {
    print('Exception when calling ProfilePictureApi->aPIV3ProfilePictureControllerGetProfilePictureGet: $e\n');
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **xAccessToken** | **String**| Access Token | 
 **userId** | **String**| The id of the user whose profile-picture is requested. | [optional] 

### Return type

[**ProfilePictureDTO**](ProfilePictureDTO.md)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/json, text/json

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet**
> bool aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet(xAccessToken)

Returns whether the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = ProfilePictureApi();
final xAccessToken = xAccessToken_example; // String | Access Token

try {
    final result = api_instance.aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet(xAccessToken);
    print(result);
} catch (e) {
    print('Exception when calling ProfilePictureApi->aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet: $e\n');
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **xAccessToken** | **String**| Access Token | 

### Return type

**bool**

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: text/plain, application/json, text/json

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

# **aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut**
> aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut(xAccessToken, enabled)

Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.

### Example
```dart
import 'package:openapi/api.dart';

final api_instance = ProfilePictureApi();
final xAccessToken = xAccessToken_example; // String | Access Token
final enabled = true; // bool | Whether the profile-pictures should be retrieved from Gravatar.

try {
    api_instance.aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut(xAccessToken, enabled);
} catch (e) {
    print('Exception when calling ProfilePictureApi->aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut: $e\n');
}
```

### Parameters

Name | Type | Description  | Notes
------------- | ------------- | ------------- | -------------
 **xAccessToken** | **String**| Access Token | 
 **enabled** | **bool**| Whether the profile-pictures should be retrieved from Gravatar. | [optional] 

### Return type

void (empty response body)

### Authorization

No authorization required

### HTTP request headers

 - **Content-Type**: Not defined
 - **Accept**: Not defined

[[Back to top]](#) [[Back to API list]](../README.md#documentation-for-api-endpoints) [[Back to Model list]](../README.md#documentation-for-models) [[Back to README]](../README.md)

