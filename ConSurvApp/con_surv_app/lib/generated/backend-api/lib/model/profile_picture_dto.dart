//
// AUTO-GENERATED FILE, DO NOT MODIFY!
//
// @dart=2.18

// ignore_for_file: unused_element, unused_import
// ignore_for_file: always_put_required_named_parameters_first
// ignore_for_file: constant_identifier_names
// ignore_for_file: lines_longer_than_80_chars

part of openapi.api;

class ProfilePictureDTO {
  /// Returns a new [ProfilePictureDTO] instance.
  ProfilePictureDTO({
    this.pictureAsBase64,
    this.mimeType,
  });

  /// The base64-encoded picture, or null if no picture is available for the user.
  String? pictureAsBase64;

  /// The MIME-type of the picture, or null if no picture is available for the user.
  String? mimeType;

  @override
  bool operator ==(Object other) => identical(this, other) || other is ProfilePictureDTO &&
    other.pictureAsBase64 == pictureAsBase64 &&
    other.mimeType == mimeType;

  @override
  int get hashCode =>
    // ignore: unnecessary_parenthesis
    (pictureAsBase64 == null ? 0 : pictureAsBase64!.hashCode) +
    (mimeType == null ? 0 : mimeType!.hashCode);

  @override
  String toString() => 'ProfilePictureDTO[pictureAsBase64=$pictureAsBase64, mimeType=$mimeType]';

  Map<String, dynamic> toJson() {
    final json = <String, dynamic>{};
    if (this.pictureAsBase64 != null) {
      json[r'pictureAsBase64'] = this.pictureAsBase64;
    } else {
      json[r'pictureAsBase64'] = null;
    }
    if (this.mimeType != null) {
      json[r'mimeType'] = this.mimeType;
    } else {
      json[r'mimeType'] = null;
    }
    return json;
  }

  /// Returns a new [ProfilePictureDTO] instance and imports its values from
  /// [value] if it's a [Map], null otherwise.
  // ignore: prefer_constructors_over_static_methods
  static ProfilePictureDTO? fromJson(dynamic value) {
    if (value is Map) {
      final json = value.cast<String, dynamic>();

      // Ensure that the map contains the required keys.
      // Note 1: the values aren't checked for validity beyond being non-null.
      // Note 2: this code is stripped in release mode!
      assert(() {
        return true;
      }());

      return ProfilePictureDTO(
        pictureAsBase64: mapValueOfType<String>(json, r'pictureAsBase64'),
        mimeType: mapValueOfType<String>(json, r'mimeType'),
      );
    }
    return null;
  }

  static List<ProfilePictureDTO> listFromJson(dynamic json, {bool growable = false,}) {
    final result = <ProfilePictureDTO>[];
    if (json is List && json.isNotEmpty) {
      for (final row in json) {
        final value = ProfilePictureDTO.fromJson(row);
        if (value != null) {
          result.add(value);
        }
      }
    }
    return result.toList(growable: growable);
  }

  static Map<String, ProfilePictureDTO> mapFromJson(dynamic json) {
    final map = <String, ProfilePictureDTO>{};
    if (json is Map && json.isNotEmpty) {
      json = json.cast<String, dynamic>(); // ignore: parameter_assignments
      for (final entry in json.entries) {
        final value = ProfilePictureDTO.fromJson(entry.value);
        if (value != null) {
          map[entry.key] = value;
        }
      }
    }
    return map;
  }

  // maps a json object with a list of ProfilePictureDTO-objects as value to a dart map
  static Map<String, List<ProfilePictureDTO>> mapListFromJson(dynamic json, {bool growable = false,}) {
    final map = <String, List<ProfilePictureDTO>>{};
    if (json is Map && json.isNotEmpty) {
      // ignore: parameter_assignments
      json = json.cast<String, dynamic>();
      for (final entry in json.entries) {
        map[entry.key] = ProfilePictureDTO.listFromJson(entry.value, growable: growable,);
      }
    }
    return map;
  }

  /// The list of required keys that must be present in a JSON.
  static const requiredKeys = <String>{
  };
}

