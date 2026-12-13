"""Regression coverage for the strict source-derived shader inventory."""
import importlib.util
import tempfile
import unittest
from pathlib import Path

spec = importlib.util.spec_from_file_location("package_verifier", Path(__file__).with_name("verify-windows-package.py"))
verifier = importlib.util.module_from_spec(spec)
spec.loader.exec_module(verifier)

class ShaderInventoryTests(unittest.TestCase):
    def test_inventory(self):
        with tempfile.TemporaryDirectory() as temp:
            game = Path(temp)
            (game / "shaders").mkdir()
            packed = {}
            for i in range(23):
                name = f"shaders/Test{i:02}.gdshader"
                data = f"shader_type spatial; // {i}".encode()
                (game / name).write_bytes(data)
                packed[name] = data
            self.assertEqual(len(verifier.verify_shaders(packed, game)), 23)
            name = next(iter(packed))
            with self.assertRaises(ValueError):
                verifier.verify_shaders({k: v for k, v in packed.items() if k != name}, game)
            with self.assertRaises(ValueError):
                verifier.verify_shaders({**packed, name: b"changed"}, game)
            with self.assertRaises(ValueError):
                verifier.verify_shaders({**packed, "shaders/Unexpected.gdshader": b"extra"}, game)

if __name__ == "__main__":
    unittest.main()
