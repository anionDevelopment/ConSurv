select `DetectedMoment`
	from MotionDetections
	where `CameraId`=@CameraId
		and (@FromMoment is null or `DetectedMoment`>=@FromMoment)
		and (@UntilMoment is null or `DetectedMoment`<=@UntilMoment)
	order by `DetectedMoment`;
