from locust import HttpUser, task, between

class BlogersUser(HttpUser):
    wait_time = between(1, 2)

    @task
    def get_blogers(self):
        self.client.get("/api/blogers")