"""Exercise the running JSON API with synthetic data and validate every response."""
import argparse
import base64
import hashlib
import json
import secrets
import urllib.error
import urllib.request


def encoded_hash(password: str) -> str:
    salt = secrets.token_bytes(16)
    digest = hashlib.pbkdf2_hmac("sha256", password.encode(), salt, 600_000)
    return "pbkdf2-sha256$600000$" + "$".join(
        base64.b64encode(value).decode() for value in (salt, digest)
    )


def request(base, method, path, status, body=None):
    data = None if body is None else json.dumps(body).encode()
    req = urllib.request.Request(
        base + path, data=data, method=method, headers={"Content-Type": "application/json"}
    )
    try:
        reply = urllib.request.urlopen(req, timeout=15)
    except urllib.error.HTTPError as error:
        reply = error
    with reply:
        assert reply.status == status, (method, path, reply.status, reply.read())
        value = json.load(reply)
    assert "passHash" not in value
    print(f"{method:6s} {path:16s} HTTP {status}  {json.dumps(value)}")
    return value


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--base", default="http://127.0.0.1:5095")
    args = parser.parse_args()
    digest = encoded_hash(secrets.token_urlsafe(20))
    login = "reader_" + secrets.token_hex(2)
    path = "/user"
    user = request(args.base, "POST", path, 201, {"Login": login, "PassHash": digest})
    request(args.base, "POST", path, 409, {"Login": login.upper(), "PassHash": digest})
    request(args.base, "POST", path, 400, {"Login": "invalid!", "PassHash": "plaintext"})
    request(args.base, "POST", path, 400, {"Login": "valid_login", "PassHash": "plaintext"})
    item = f"{path}/{user['id']}"
    assert request(args.base, "GET", item, 200) == user
    edited = request(args.base, "PUT", item, 200, {"Login": login + "_new", "PassHash": digest})
    assert edited["login"] == login + "_new"
    assert request(args.base, "DELETE", item, 200)["deleted"] is True
    request(args.base, "GET", item, 404)
