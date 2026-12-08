//
// AUTO-GENERATED FILE, DO NOT MODIFY!
//
// @dart=2.18

// ignore_for_file: unused_element, unused_import
// ignore_for_file: always_put_required_named_parameters_first
// ignore_for_file: constant_identifier_names
// ignore_for_file: lines_longer_than_80_chars

part of openapi.api;

class UserPreferencesDTO {
  /// Returns a new [UserPreferencesDTO] instance.
  UserPreferencesDTO({
    this.timeFormat,
  });

  /// The format in which timestamps are shown: \"Iso8601\", \"American\" or \"European\".
  String? timeFormat;

  @override
  bool operator ==(Object other) => identical(this, other) || other is UserPreferencesDTO &&
    other.timeFormat == timeFormat;

  @override
  int get hashCode =>
    // ignore: unnecessary_parenthesis
    (timeFormat == null ? 0 : timeFormat!.hashCode);

  @override
  String toString() => 'UserPreferencesDTO[timeFormat=$timeFormat]';

  Map<String, dynamic> toJson() {
    final json = <String, dynamic>{};
    if (this.timeFormat != null) {
      json[r'timeFormat'] = this.timeFormat;
    } else {
      json[r'timeFormat'] = null;
    }
    return json;
  }

  /// Returns a new [UserPreferencesDTO] instance and imports its values from
  /// [value] if it's a [Map], null otherwise.
  // ignore: prefer_constructors_over_static_methods
  static UserPreferencesDTO? fromJson(dynamic value) {
    if (value is Map) {
      final json = value.cast<String, dynamic>();

      // Ensure that the map contains the required keys.
      // Note 1: the values aren't checked for validity beyond being non-null.
      // Note 2: this code is stripped in release mode!
      assert(() {
        return true;
      }());

      return UserPreferencesDTO(
        timeFormat: mapValueOfType<String>(json, r'timeFormat'),
      );
    }
    return null;
  }

  static List<UserPreferencesDTO> listFromJson(dynamic json, {bool growable = false,}) {
    final result = <UserPreferencesDTO>[];
    if (json is List && json.isNotEmpty) {
      for (final row in json) {
        final value = UserPreferencesDTO.fromJson(row);
        if (value != null) {
          result.add(value);
        }
      }
    }
    return result.toList(growable: growable);
  }

  static Map<String, UserPreferencesDTO> mapFromJson(dynamic json) {
    final map = <String, UserPreferencesDTO>{};
    if (json is Map && json.isNotEmpty) {
      json = json.cast<String, dynamic>(); // ignore: parameter_assignments
      for (final entry in json.entries) {
        final value = UserPreferencesDTO.fromJson(entry.value);
        if (value != null) {
          map[entry.key] = value;
        }
      }
    }
    return map;
  }

  // maps a json object with a list of UserPreferencesDTO-objects as value to a dart map
  static Map<String, List<UserPreferencesDTO>> mapListFromJson(dynamic json, {bool growable = false,}) {
    final map = <String, List<UserPreferencesDTO>>{};
    if (json is Map && json.isNotEmpty) {
      // ignore: parameter_assignments
      json = json.cast<String, dynamic>();
      for (final entry in json.entries) {
        map[entry.key] = UserPreferencesDTO.listFromJson(entry.value, growable: growable,);
      }
    }
    return map;
  }

  /// The list of required keys that must be present in a JSON.
  static const requiredKeys = <String>{
  };
}

