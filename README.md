## BookingsApi

A simple .NET demo API for a holiday booking platform.

## Installing and running the project with Docker
This API supports [Docker](https://www.docker.com/) enabling the project to be run anywhere that has Docker installed. In order to run through Docker navigate to the relevant directory and run the following commands:

```
docker build -t <imageName> .
docker run -p 8080:8080 -e ASPNETCORE_ENVIRONMENT=Development -e ASPNETCORE_HTTP_PORTS=8080 --name <containerName> <imageName>
```
where your image name and container name can be any value that you choose. Generally recommended to tie into your project name, particularly with the image name.

The API Swagger environment can then be accessed on [http://localhost:8080/swagger/index.html](http://localhost:8080/swagger/index.html). Note that you can change the port from 8080 should you desire.

Alternatively, if you have Visual Studio installed, there is a launch settings profile (`Container(Docker)`) that will allow you to build and run the container directly from Visual Studio.
