## ADDED Requirements

### Requirement: The recordings of a camera are read from the filesystem

`CameraController/ListVideosOfCamera/{cameraId}` SHALL return the filename, the start-moment and the duration of every
recording of exactly the camera of the url. The recordings SHALL be read from the filesystem when they are requested and SHALL NOT be
stored in the database. The creation-time of the file SHALL be used as start-moment, and the duration
SHALL be read from the metadata of the file.

#### Scenario: A recording was not finished properly

- **WHEN** an older recording has no readable metadata, for example because the server was switched off while it was written
- **THEN** the recording is contained without a duration

#### Scenario: A recording was removed from the filesystem

- **WHEN** a file was removed from the recordings-folder of a camera and the recordings are requested afterwards
- **THEN** the removed recording is not contained

#### Scenario: The camera never recorded

- **WHEN** the recordings of a camera which has no recordings-folder are requested
- **THEN** an empty list is returned

#### Scenario: The camera does not exist

- **WHEN** the recordings are requested for a camera-id which does not exist
- **THEN** the request is answered with 404

### Requirement: An unfinished recording is not offered

The recording which is currently being written SHALL NOT be contained in the list, because it is not playable until it is
finished.

#### Scenario: The camera is recording

- **WHEN** the recordings of a camera which is recording are requested
- **THEN** the finished recordings are returned without the one which is being written

### Requirement: A recording is downloadable

`CameraController/DownloadVideo/{cameraId}/{filename}` SHALL return the recording as `video/mp4`. It SHALL be sent as stream
without loading the file into the memory completely, and the request of a range SHALL be supported. The filename SHALL NOT
be usable to access a file outside of the recordings-folder of the camera.

#### Scenario: The filename contains a path

- **WHEN** a filename which is not a plain filename is requested
- **THEN** the request is answered with 400

#### Scenario: The recording does not exist

- **WHEN** a recording which does not exist is requested
- **THEN** the request is answered with 404

### Requirement: The recordings are not sensitive data

The actions `ListVideosOfCamera` and `DownloadVideo` SHALL be marked with `ReadOnlyOperation` and SHALL NOT be marked with
`RetrievesSensitiveData`, because the recordings are not considered as sensitive data.

#### Scenario: An access-token without permissions is used

- **WHEN** one of the actions is called with an access-token which is allowed neither to modify nor to retrieve sensitive
  data
- **THEN** the request is answered as with any other access-token of the user

### Requirement: The camera-page shows the recordings

The camera-page SHALL show a table with the recordings of the camera below the live-stream, with the columns timestamp,
filename, duration and actions. It SHALL be sorted by the timestamp in descending order by default, and a click on the
header of the timestamp, of the filename or of the duration SHALL sort all recordings by this column, alternating between ascending and descending.

#### Scenario: The page is opened

- **WHEN** a user opens the page of a camera which has recordings
- **THEN** the table shows the newest recording first

#### Scenario: A header is clicked

- **WHEN** the user clicks the header of the column by which the table is sorted
- **THEN** the direction of the sorting is reversed

### Requirement: A recording can be viewed and downloaded by the table

Every row SHALL offer the actions view and download. View SHALL open the mp4-file itself in a new tab, without embedding it
into a page of the web-ui, so that the player of the browser plays it. Download SHALL save the file with its filename. The
access-token SHALL NOT become part of an address.

#### Scenario: A recording is viewed

- **WHEN** the user clicks on view
- **THEN** a new tab opens, in which the browser plays the recording

#### Scenario: A recording is downloaded

- **WHEN** the user clicks on download
- **THEN** the browser saves the recording with its filename
