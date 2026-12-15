select "DetectedMoment"
	from "MotionDetections"
	where "CameraId"=@CameraId
		and (cast(@FromMoment as timestamp with time zone) is null or "DetectedMoment">=cast(@FromMoment as timestamp with time zone))
		and (cast(@UntilMoment as timestamp with time zone) is null or "DetectedMoment"<=cast(@UntilMoment as timestamp with time zone))
	order by "DetectedMoment";
