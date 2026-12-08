//
// AUTO-GENERATED FILE, DO NOT MODIFY!
//
// @dart=2.18

// ignore_for_file: unused_element, unused_import
// ignore_for_file: always_put_required_named_parameters_first
// ignore_for_file: constant_identifier_names
// ignore_for_file: lines_longer_than_80_chars

part of openapi.api;


class ProfilePictureApi {
  ProfilePictureApi([ApiClient? apiClient]) : apiClient = apiClient ?? defaultApiClient;

  final ApiClient apiClient;

  /// Returns the profile-picture of the given user.
  ///
  /// Note: This method returns the HTTP [Response].
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  ///
  /// * [String] userId:
  ///   The id of the user whose profile-picture is requested.
  Future<Response> aPIV3ProfilePictureControllerGetProfilePictureGetWithHttpInfo(String xAccessToken, { String? userId, Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/ProfilePictureController/GetProfilePicture';

    // ignore: prefer_final_locals
    Object? postBody;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

    if (userId != null) {
      queryParams.addAll(_queryParams('', 'userId', userId));
    }

    headerParams[r'X-AccessToken'] = parameterToString(xAccessToken);

    const contentTypes = <String>[];


    return apiClient.invokeAPI(
      path,
      'GET',
      queryParams,
      postBody,
      headerParams,
      formParams,
      contentTypes.isEmpty ? null : contentTypes.first,
      abortTrigger: abortTrigger,
    );
  }

  /// Returns the profile-picture of the given user.
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  ///
  /// * [String] userId:
  ///   The id of the user whose profile-picture is requested.
  Future<ProfilePictureDTO?> aPIV3ProfilePictureControllerGetProfilePictureGet(String xAccessToken, { String? userId, Future<void>? abortTrigger, }) async {
    final response = await aPIV3ProfilePictureControllerGetProfilePictureGetWithHttpInfo(xAccessToken, userId: userId, abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
    // When a remote server returns no body with a status of 204, we shall not decode it.
    // At the time of writing this, `dart:convert` will throw an "Unexpected end of input"
    // FormatException when trying to decode an empty string.
    if (response.body.isNotEmpty && response.statusCode != HttpStatus.noContent) {
      return await apiClient.deserializeAsync(await _decodeBodyBytes(response), 'ProfilePictureDTO',) as ProfilePictureDTO;
    
    }
    return null;
  }

  /// Returns whether the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.
  ///
  /// Note: This method returns the HTTP [Response].
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  Future<Response> aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGetWithHttpInfo(String xAccessToken, { Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/ProfilePictureController/GetProfilePicturesFromGravatarAreEnabled';

    // ignore: prefer_final_locals
    Object? postBody;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

    headerParams[r'X-AccessToken'] = parameterToString(xAccessToken);

    const contentTypes = <String>[];


    return apiClient.invokeAPI(
      path,
      'GET',
      queryParams,
      postBody,
      headerParams,
      formParams,
      contentTypes.isEmpty ? null : contentTypes.first,
      abortTrigger: abortTrigger,
    );
  }

  /// Returns whether the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  Future<bool?> aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGet(String xAccessToken, { Future<void>? abortTrigger, }) async {
    final response = await aPIV3ProfilePictureControllerGetProfilePicturesFromGravatarAreEnabledGetWithHttpInfo(xAccessToken, abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
    // When a remote server returns no body with a status of 204, we shall not decode it.
    // At the time of writing this, `dart:convert` will throw an "Unexpected end of input"
    // FormatException when trying to decode an empty string.
    if (response.body.isNotEmpty && response.statusCode != HttpStatus.noContent) {
      return await apiClient.deserializeAsync(await _decodeBodyBytes(response), 'bool',) as bool;
    
    }
    return null;
  }

  /// Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.
  ///
  /// Note: This method returns the HTTP [Response].
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  ///
  /// * [bool] enabled:
  ///   Whether the profile-pictures should be retrieved from Gravatar.
  Future<Response> aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPutWithHttpInfo(String xAccessToken, { bool? enabled, Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/ProfilePictureController/SetProfilePicturesFromGravatarAreEnabled';

    // ignore: prefer_final_locals
    Object? postBody;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

    if (enabled != null) {
      headerParams[r'enabled'] = parameterToString(enabled);
    }
    headerParams[r'X-AccessToken'] = parameterToString(xAccessToken);

    const contentTypes = <String>[];


    return apiClient.invokeAPI(
      path,
      'PUT',
      queryParams,
      postBody,
      headerParams,
      formParams,
      contentTypes.isEmpty ? null : contentTypes.first,
      abortTrigger: abortTrigger,
    );
  }

  /// Enables or disables that the profile-pictures of the users are retrieved from Gravatar. Requires administrator privileges.
  ///
  /// Parameters:
  ///
  /// * [String] xAccessToken (required):
  ///   Access Token
  ///
  /// * [bool] enabled:
  ///   Whether the profile-pictures should be retrieved from Gravatar.
  Future<void> aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPut(String xAccessToken, { bool? enabled, Future<void>? abortTrigger, }) async {
    final response = await aPIV3ProfilePictureControllerSetProfilePicturesFromGravatarAreEnabledPutWithHttpInfo(xAccessToken, enabled: enabled, abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
  }
}
