select "Id", "UserId", "Name", "ValueHash", "ExpiredMoment"
	from "UserAccessTokens"
	where "ValueHash"=@ValueHash;
