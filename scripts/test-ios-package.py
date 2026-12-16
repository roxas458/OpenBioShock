#!/usr/bin/env python3
import importlib.util
import pathlib
import struct
import unittest
spec=importlib.util.spec_from_file_location("verify_ios",pathlib.Path(__file__).with_name("verify-ios-package.py"))
module=importlib.util.module_from_spec(spec)
spec.loader.exec_module(module)
def header(cpu=0x0100000c,platform=2,cmdsize=24):
    return struct.pack("<8I",0xfeedfacf,cpu,0,2,1,24,0,0)+struct.pack("<6I",0x32,cmdsize,platform,0,0,0)
class MachoTests(unittest.TestCase):
    def test_device(self): module.check_macho(header())
    def test_simulator(self):
        with self.assertRaises(ValueError): module.check_macho(header(platform=7))
    def test_x64(self):
        with self.assertRaises(ValueError): module.check_macho(header(cpu=0x01000007))
    def test_invalid_length(self):
        with self.assertRaises(ValueError): module.check_macho(header(cmdsize=99))
    def test_truncated(self):
        with self.assertRaises(ValueError): module.check_macho(header()[:-1])
if __name__=="__main__": unittest.main()
