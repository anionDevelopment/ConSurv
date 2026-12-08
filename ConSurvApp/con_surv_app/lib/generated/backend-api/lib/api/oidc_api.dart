//
// AUTO-GENERATED FILE, DO NOT MODIFY!
//
// @dart=2.18

// ignore_for_file: unused_element, unused_import
// ignore_for_file: always_put_required_named_parameters_first
// ignore_for_file: constant_identifier_names
// ignore_for_file: lines_longer_than_80_chars

part of openapi.api;


class OIDCApi {
  OIDCApi([ApiClient? apiClient]) : apiClient = apiClient ?? defaultApiClient;

  final ApiClient apiClient;

  /// Exchanges the OIDC authorization code for a ConSurv access token. Creates a new ConSurv account for the user on their first login via this provider.
  ///
  /// Note: This method returns the HTTP [Response].
  ///
  /// Parameters:
  ///
  /// * [OIDCCallbackRequestDTO] oIDCCallbackRequestDTO:
  Future<Response> aPIV3OIDCControllerExchangeOIDCCodePostWithHttpInfo({ OIDCCallbackRequestDTO? oIDCCallbackRequestDTO, Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/OIDCController/ExchangeOIDCCode';

    // ignore: prefer_final_locals
    Object? postBody = oIDCCallbackRequestDTO;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

    const contentTypes = <String>['application/json', 'text/json', 'application/*+json'];


    return apiClient.invokeAPI(
      path,
      'POST',
      queryParams,
      postBody,
      headerParams,
      formParams,
      contentTypes.isEmpty ? null : contentTypes.first,
      abortTrigger: abortTrigger,
    );
  }

  /// Exchanges the OIDC authorization code for a ConSurv access token. Creates a new ConSurv account for the user on their first login via this provider.
  ///
  /// Parameters:
  ///
  /// * [OIDCCallbackRequestDTO] oIDCCallbackRequestDTO:
  Future<AccessToken?> aPIV3OIDCControllerExchangeOIDCCodePost({ OIDCCallbackRequestDTO? oIDCCallbackRequestDTO, Future<void>? abortTrigger, }) async {
    final response = await aPIV3OIDCControllerExchangeOIDCCodePostWithHttpInfo(oIDCCallbackRequestDTO: oIDCCallbackRequestDTO, abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
    // When a remote server returns no body with a status of 204, we shall not decode it.
    // At the time of writing this, `dart:convert` will throw an "Unexpected end of input"
    // FormatException when trying to decode an empty string.
    if (response.body.isNotEmpty && response.statusCode != HttpStatus.noContent) {
      return await apiClient.deserializeAsync(await _decodeBodyBytes(response), 'AccessToken',) as AccessToken;
    
    }
    return null;
  }

  /// Returns the list of configured OIDC providers. An empty list means OIDC login is not available.
  ///
  /// Note: This method returns the HTTP [Response].
  Future<Response> aPIV3OIDCControllerGetOIDCProvidersGetWithHttpInfo({ Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/OIDCController/GetOIDCProviders';

    // ignore: prefer_final_locals
    Object? postBody;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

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

  /// Returns the list of configured OIDC providers. An empty list means OIDC login is not available.
  Future<List<OIDCProviderDTO>?> aPIV3OIDCControllerGetOIDCProvidersGet({ Future<void>? abortTrigger, }) async {
    final response = await aPIV3OIDCControllerGetOIDCProvidersGetWithHttpInfo(abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
    // When a remote server returns no body with a status of 204, we shall not decode it.
    // At the time of writing this, `dart:convert` will throw an "Unexpected end of input"
    // FormatException when trying to decode an empty string.
    if (response.body.isNotEmpty && response.statusCode != HttpStatus.noContent) {
      final responseBody = await _decodeBodyBytes(response);
      return (await apiClient.deserializeAsync(responseBody, 'List<OIDCProviderDTO>') as List)
        .cast<OIDCProviderDTO>()
        .toList(growable: false);

    }
    return null;
  }

  /// Initiates an OIDC login for the specified provider. Returns the authorization URL to redirect the user to.
  ///
  /// Note: This method returns the HTTP [Response].
  ///
  /// Parameters:
  ///
  /// * [String] providerId:
  ///   The id of the OIDC provider (e.g. \"keycloak-1\").
  Future<Response> aPIV3OIDCControllerInitiateOIDCLoginGetWithHttpInfo({ String? providerId, Future<void>? abortTrigger, }) async {
    // ignore: prefer_const_declarations
    final path = r'/API/v3/OIDCController/InitiateOIDCLogin';

    // ignore: prefer_final_locals
    Object? postBody;

    final queryParams = <QueryParam>[];
    final headerParams = <String, String>{};
    final formParams = <String, String>{};

    if (providerId != null) {
      queryParams.addAll(_queryParams('', 'providerId', providerId));
    }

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

  /// Initiates an OIDC login for the specified provider. Returns the authorization URL to redirect the user to.
  ///
  /// Parameters:
  ///
  /// * [String] providerId:
  ///   The id of the OIDC provider (e.g. \"keycloak-1\").
  Future<OIDCInitiationDTO?> aPIV3OIDCControllerInitiateOIDCLoginGet({ String? providerId, Future<void>? abortTrigger, }) async {
    final response = await aPIV3OIDCControllerInitiateOIDCLoginGetWithHttpInfo(providerId: providerId, abortTrigger: abortTrigger,);
    if (response.statusCode >= HttpStatus.badRequest) {
      throw ApiException(response.statusCode, await _decodeBodyBytes(response));
    }
    // When a remote server returns no body with a status of 204, we shall not decode it.
    // At the time of writing this, `dart:convert` will throw an "Unexpected end of input"
    // FormatException when trying to decode an empty string.
    if (response.body.isNotEmpty && response.statusCode != HttpStatus.noContent) {
      return await apiClient.deserializeAsync(await _decodeBodyBytes(response), 'OIDCInitiationDTO',) as OIDCInitiationDTO;
    
    }
    return null;
  }
}
