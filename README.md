# directors-assistant

listen on kafka for commands, execute without question


Depends on librdkafka.redist, but confluent's nuget package doesn't know that.
and worse, it sounds like the point where it just mysteriously loses an exception is where it would try to load it itself