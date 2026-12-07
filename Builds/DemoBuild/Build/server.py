from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer

class Handler(SimpleHTTPRequestHandler):
    def do_GET(self):
        if self.path == "/google.com":
            self.send_response(302)
            self.send_header("Location", "https://curly-space-potato-v6wr7jx96j692x779-5000.app.github.dev/shop.html")
            self.end_headers()
        else:
            super().do_GET()

ThreadingHTTPServer(("0.0.0.0", 8000), Handler).serve_forever()
